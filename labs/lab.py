#!/usr/bin/env python3
"""Run the examples of the knowledge base on your machine.

    python labs/lab.py up postgresql            start the server and install Python clients
    python labs/lab.py export postgresql 05     write runnable files into labs/work/
    python labs/lab.py run postgresql 05 advanced
    python labs/lab.py check postgresql         run everything, report unexpected errors
    python labs/lab.py shell postgresql         interactive psql / clickhouse-client
    python labs/lab.py down                     stop all servers and delete their data

Files in labs/work/ are generated from the .md documents: edit the copies freely,
the next export overwrites them. Needs only the standard library; Docker for the servers.
"""
import argparse
import ast
import io
import os
import re
import shutil
import signal
import socket
import subprocess
import sys
import traceback
import venv
from pathlib import Path

LABS = Path(__file__).resolve().parent
ROOT = LABS.parent
WORK = LABS / 'work'
VENV = LABS / '.venv'
SETUP = LABS / 'setup'
EXPECTED = LABS / 'expected'
DOCS = ['overview', 'basics', 'advanced', 'expert', 'exercises']
KINDS = ['modules', 'libraries', 'recipes', 'tools']
BLOCK = re.compile(r'^[ \t]*```(\w+)[^\n]*\n(.*?)^[ \t]*```[ \t]*$', re.M | re.S)

# lang: which code blocks are runnable. preload: later documents rely on the data of basics.
# variable in labs/.env -> default host port
PORTS = {'postgresql': {'LAB_PG_PORT': 5432}, 'clickhouse': {'LAB_CH_HTTP_PORT': 8123, 'LAB_CH_PORT': 9000}}

TRACKS = {
    'postgresql': dict(profile='postgresql', preload={'sql', 'python'}, sql='postgres'),
    'clickhouse': dict(profile='clickhouse', preload=set(), sql='clickhouse'),
    'opensearch': dict(profile='opensearch', preload={'python'}, sql=None, python=('python', 'console')),
}
# tracks whose examples need no server
for _name in ('python', 'algorithms', 'computer-architecture', 'operating-systems', 'cryptography',
              'software-design', 'llm', 'claude'):
    TRACKS[_name] = dict(profile=None, preload=set(), sql=None)
for _name in ('kafka', 'rabbitmq'):
    TRACKS[_name] = dict(profile=_name, preload={'python'}, sql=None)
TRACKS['mssql'] = dict(profile='mssql', preload={'sql'}, sql='mssql')
PORTS['mssql'] = {'LAB_MSSQL_PORT': 1433}
# tracks where every code block is a program of its own: languages of the blocks, extension, how to run
PROGRAMS = {
    'javascript': (('js', 'javascript'), 'js', ['node']),
    'typescript': (('ts', 'typescript'), 'ts', ['node', '--experimental-transform-types']),
    'rxjs': (('ts',), 'ts', ['node', '--experimental-transform-types']),
    'golang': (('go',), 'go', ['go', 'run']),
    'rust': (('rust',), 'rs', ['rustc', '--edition', '2024']),
}
NPM = {'rxjs': ['rxjs@7.8.2'], 'javascript': ['commander', 'date-fns', 'fastify', 'pino', 'zod'],
       'typescript': ['ts-pattern', 'vitest', 'zod']}
for _name in PROGRAMS:
    TRACKS[_name] = dict(profile=None, preload=set(), sql=None)
# materials that need another stand than the rest of their track: (profile, its first container)
VARIANTS = {
    ('clickhouse', '13-integrations'): ('ch-integrations', 'learn-s3'),
    ('opensearch', '07-cluster-and-shards'): ('os-cluster', 'os-node1'),
    ('opensearch', '11-security'): ('os-security', 'learn-os-secure'),
    ('opensearch', '15-elasticsearch'): ('elasticsearch', 'learn-es'),
    ('opensearch', 'opensearch-dashboards'): ('os-dashboards', 'learn-dashboards'),
}
# they publish the same port 9200, so only one of them runs at a time
SEARCH_NODES = ['opensearch', 'dashboards', 'os-node1', 'os-node2', 'os-node3', 'os-secure', 'elasticsearch', 'opensearch-beside']
# a block is a file of the example project: "`name.py`:" before it, or "# name.py" as its first line
LABEL = re.compile(r'`([A-Za-z_.][\w./-]*\.(?:py|toml|csv|json|ini|txt|yaml|js|mjs|cjs|ts|go))`[^`\n]{0,40}:\s*\Z')
MODULE = re.compile(r'# ((?:[A-Za-z_]\w*/)*[A-Za-z_]\w*\.py)\b')

SHELLS = {'postgresql': ['learn-postgres', 'psql', '-U', 'postgres', '-d', 'lab'],
          'clickhouse': ['learn-ch', 'clickhouse-client', '-d', 'lab'],
          'mssql': ['learn-mssql', '/opt/mssql-tools18/bin/sqlcmd', '-C', '-I', '-S', 'localhost',
                    '-U', 'sa', '-P', 'Learn_Passw0rd!', '-d', 'lab']}

PG_RESET = """-- Stop at once on any server but the lab one: the next statements drop databases and roles.
\\set ON_ERROR_STOP on
DO $$ BEGIN
  IF current_setting('learn.lab', true) IS DISTINCT FROM 'on' THEN
    RAISE EXCEPTION 'not the lab server: python labs/lab.py up postgresql';
  END IF;
END $$;
\\set ON_ERROR_STOP off
\\c learn
SELECT format('DROP DATABASE %I WITH (FORCE)', datname) FROM pg_database
 WHERE current_setting('learn.lab', true) = 'on' AND datname NOT IN ('postgres', 'learn', 'template0', 'template1') \\gexec
SELECT format('DROP OWNED BY %I', rolname) FROM pg_roles
 WHERE current_setting('learn.lab', true) = 'on' AND rolname !~ '^pg_' AND rolname <> 'postgres' \\gexec
SELECT format('DROP ROLE %I', rolname) FROM pg_roles
 WHERE current_setting('learn.lab', true) = 'on' AND rolname !~ '^pg_' AND rolname <> 'postgres' \\gexec
CREATE DATABASE lab;
\\c lab
"""
MSSQL_RESET = """-- Does nothing on any server but the lab one: the next statements drop databases and logins.
IF @@SERVERNAME <> 'learn-mssql' SET NOEXEC ON;
GO
USE master;
DECLARE @drop nvarchar(max) = N'';
SELECT @drop += N'ALTER DATABASE ' + QUOTENAME(name) + N' SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE '
              + QUOTENAME(name) + N';' FROM sys.databases WHERE database_id > 4;
SELECT @drop += N'DROP LOGIN ' + QUOTENAME(name) + N';' FROM sys.sql_logins WHERE name <> 'sa' AND name NOT LIKE '##%';
EXEC (@drop);
GO
CREATE DATABASE lab;
GO
USE lab;
GO
"""
CH_RESET = 'DROP DATABASE IF EXISTS lab SYNC;\nCREATE DATABASE lab;\nUSE lab;\n'


def read(path):
    return io.open(path, encoding='utf-8').read().replace('\r\n', '\n')


def dedent(code):
    lines = code.split('\n')
    pad = min((len(line) - len(line.lstrip()) for line in lines if line.strip()), default=0)
    return '\n'.join(line[pad:] for line in lines).rstrip() + '\n'


def blocks(path, lang):
    """Code blocks of the given languages: (code, output that follows it, file name or None)."""
    langs = (lang,) if isinstance(lang, str) else lang
    if not path.exists():
        return []
    text = read(path)
    found = list(BLOCK.finditer(text))
    # labs/setup/<track>/<material>.names: "doc number file.py" for files the text does not label
    names = {}
    for line in setup_file(path.parts[-4], f'{path.parts[-2]}.names').splitlines():
        doc, number, name = line.split()
        if path.name == f'{doc}.ru.md':
            names[int(number)] = name
    result = []
    for i, match in enumerate(found):
        label = LABEL.search(text[max(0, match.start() - 160):match.start()])
        if match.group(1) not in langs and not (label and match.group(1) != 'console'):
            continue
        output = None
        following = found[i + 1] if i + 1 < len(found) else None
        if following and following.group(1) == 'text' and not text[match.end():following.start()].strip():
            output = dedent(following.group(2))
        code = dedent(match.group(2))
        comment_name = MODULE.match(code) if match.group(1) == 'python' else None
        name = label.group(1) if label else comment_name.group(1) if comment_name else None
        name = names.get(len(result) + 1, name)
        if code.startswith('>>> '):      # an interactive session: keep what was typed
            code = ''.join(line[4:] + '\n' for line in code.split('\n') if line[:4] in ('>>> ', '... '))
        result.append((as_python(code) if match.group(1) == 'console' else code, output, name))
    return result


def as_python(console):
    """Turn Dev Tools requests ("GET /index/_search" plus a JSON body) into calls of rest()."""
    requests = []
    for line in console.splitlines():
        head = re.match(r'(GET|PUT|POST|DELETE|HEAD) +(\S+)\s*$', line)
        if head:
            requests.append([head.group(1), '/' + head.group(2).lstrip('/'), []])
        elif requests and line.strip():
            requests[-1][2].append(line)
    calls = []
    for method, path, body in requests:
        argument = ', ' + repr('\n'.join(body) + '\n') if body else ''
        calls.append(f'rest("{method}", "{path}"{argument})')
    return ''.join(call + '\n' for call in calls)


def materials(track, pattern=''):
    for kind in KINDS:
        base = ROOT / 'tracks' / track / kind
        for path in sorted(base.glob('*')) if base.exists() else []:
            if (path / 'overview.ru.md').exists() and pattern in path.name:
                yield path


def comment(text, mark):
    return ''.join(f'{mark} {line}'.rstrip() + '\n' for line in text.rstrip('\n').split('\n'))


def setup_file(track, name):
    path = SETUP / track / name
    return read(path) if path.exists() else ''


def preloaded(track, doc, kind, doc_setup):
    """Documents whose code runs first. A setup file can set them: "# after: basics advanced"."""
    first = doc_setup.split('\n', 1)[0]
    listed = re.match(r'(?:#|--) after:(.*)', first)
    if listed:
        return listed.group(1).split()
    skip = ('basics', 'overview') if TRACKS[track]['sql'] == 'postgres' and kind == 'sql' else ('basics',)
    return ['basics'] if kind in TRACKS[track]['preload'] and doc not in skip else []


def script(code):
    """A listing for two terminals ("-- A ... -- B") cannot run as one script: keep it as a comment."""
    if re.search(r'^-- A\b', code, re.M) and re.search(r'-- B\b', code):
        return ('-- Two sessions: open two terminals with "python labs/lab.py shell <track>"\n'
                '-- and type the lines of A and B in this order.\n' + comment(code, '--'))
    return code


def reopened(material, code):
    """The psycopg document shows later lines "inside an open connection": keep one for them."""
    if material.name == 'psycopg' and re.search(r'^with psycopg\.connect\(.* as conn:', code, re.M):
        return ('\n# %% a connection for the lines that follow\n'
                'conn = psycopg.connect(os.environ["DATABASE_URL"], autocommit=True)\n')
    return ''


def build_sql(track, material, doc):
    dialect = TRACKS[track]['sql']
    body = [b for b in blocks(material / f'{doc}.ru.md', 'sql') if not b[2]]
    if not body:
        return None
    source = (material / f'{doc}.ru.md').relative_to(ROOT).as_posix()
    out = [f'-- Generated from {source}. Run: python labs/lab.py run {track} {material.name} {doc}\n',
           '-- The script first recreates its own scratch database.\n',
           {'postgres': PG_RESET, 'clickhouse': CH_RESET, 'mssql': MSSQL_RESET}[dialect]]
    end = '\nGO\n' if dialect == 'mssql' else ''
    doc_setup = setup_file(track, f'{material.name}.{doc}.sql')
    for earlier in preloaded(track, doc, 'sql', doc_setup):
        out.append(f'\n-- ===== from {earlier} =====\n')
        out += [script(code) + end for code, _, name in blocks(material / f'{earlier}.ru.md', 'sql') if not name]
    if doc_setup:
        out.append('\n-- ===== setup for this document =====\n' + doc_setup)
    out.append(f'\n-- ===== {doc} =====\n')
    for code, output, _ in body:
        out.append('\n' + script(code) + end)
        if output:
            out.append('-- expected:\n' + comment(output, '--'))
    return ''.join(out)


HELPER = '''
import importlib, os, runpy, sys

os.chdir(os.path.dirname(os.path.abspath(__file__)))
os.makedirs("{folder}", exist_ok=True)
os.chdir("{folder}")                       # the example project lives here
sys.path.insert(0, os.getcwd())
os.environ["PYTHONPATH"] = os.getcwd()


def write_file(path, content):
    """Create or replace a file of the example project."""
    os.makedirs(os.path.dirname(path) or ".", exist_ok=True)
    with open(path, "w", encoding="utf-8") as file:
        file.write(content)
    module = path[:-3].replace("/", ".").removeprefix("src.").removesuffix(".__init__")
    for name in list(sys.modules):         # the next import must see the new version
        if name == module or name.startswith(module + "."):
            del sys.modules[name]
    importlib.invalidate_caches()
'''


def literal(text):
    quote = "'''"
    if quote in text or text.rstrip('\n').endswith(('\\', "'")):
        return repr(text)
    return f"r{quote}{text}{quote}"


def cell(code, output, name):
    if 'search.example.internal' in code and not name:      # a template for your own cluster
        return '# A template for your own cluster: put your address and run.\n' + comment(code, '#')
    if not name:
        return code
    text = f'write_file("{name}", {literal(code)})\n'
    if name.endswith('.py') and output and 'def test_' not in code:
        text += f'_ = runpy.run_path("{name}", run_name="__main__")\n'
    return text


def build_python(track, material, doc):
    langs = TRACKS[track].get('python', 'python')
    body = blocks(material / f'{doc}.ru.md', langs)
    if not body:
        return None
    source = (material / f'{doc}.ru.md').relative_to(ROOT).as_posix()
    out = [f'# Generated from {source}.\n'
           f'# Run: python labs/lab.py run {track} {material.name} {doc}\n'
           '# In VS Code every "# %%" cell can also be run with Shift+Enter.\n']
    doc_setup = setup_file(track, f'{material.name}.{doc}.py')
    first = preloaded(track, doc, 'python', doc_setup)
    earlier_docs = DOCS[1:DOCS.index(doc)] or (['basics'] if doc == 'overview' else [])
    before = [(name, code) for d in earlier_docs if d not in first
              for code, _, name in blocks(material / f'{d}.ru.md', langs) if name]
    shipped = SETUP / track / 'files'
    support = sorted(shipped.glob('*.py')) if shipped.exists() else []
    uses_files = support or before or any(name for d in first + [doc]
                                          for _, _, name in blocks(material / f'{d}.ru.md', langs))
    prelude = setup_file(track, f'{material.name}.prelude.py') or setup_file(track, 'prelude.py')
    extra = setup_file(track, f'{material.name}.py')
    if prelude or extra:
        out.append('\n# %% setup\n' + prelude + extra)
    if uses_files:
        out.append('\n# %% the folder of the example project'
                   + HELPER.replace('{folder}', f'{DOCS.index(doc)}-{doc}.files'))
        for path in support:
            out.append(f'write_file("{path.name}", {literal(read(path))})\n')
        for name, code in dict(before).items():
            out.append(f'write_file("{name}", {literal(code)})\n')
    for earlier in first:
        for code, output, name in blocks(material / f'{earlier}.ru.md', langs):
            out.append(f'\n# %% from {earlier}\n' + cell(code, None, name) + reopened(material, code))
    if doc_setup:
        out.append('\n# %% setup for this document\n' + doc_setup)
    for code, output, name in body:
        out.append(f'\n# %% {doc}\n' + cell(code, output, name))
        if output:
            out.append('# expected:\n' + comment(output, '#'))
        out.append(reopened(material, code))
    return ''.join(out).replace('__PG_PORT__', settings().get('LAB_PG_PORT', '5432'))


def export_programs(track, material, doc, number):
    """One file per code block: labs/work/<track>/<material>/<N>-<doc>/NN.<ext>."""
    languages, extension, _ = PROGRAMS[track]
    # a block with a file name is a program too ("main.go"): number it like the others
    found = [b for b in blocks(material / f'{doc}.ru.md', languages) if not (b[2] or '').endswith(('.json', '.toml', '.txt'))]
    written = []
    folder = WORK / track / material.name / f'{number}-{doc}'
    shutil.rmtree(folder, ignore_errors=True)
    # files that the text names ("`math.js`:") go next to the programs that import them
    for earlier in DOCS[1:DOCS.index(doc)] + [doc]:
        for code, _, name in blocks(material / f'{earlier}.ru.md', (*languages, 'json')):
            if name and found and '..' not in name and name not in ('package.json', 'tsconfig.json'):
                file = folder / name
                file.parent.mkdir(parents=True, exist_ok=True)
                file.write_text(code, encoding='utf-8', newline=chr(10))
    for index, (code, output, _) in enumerate(found, 1):
        suffix = extension
        if extension == 'js' and 'require(' in code and not re.search(r'^(import|export) ', code, re.M):
            suffix = 'cjs'
        mark = '//'
        text = code + ('\n' + comment('expected:\n' + output, mark) if output else '')
        target = folder / f'{index:02d}.{suffix}'
        target.parent.mkdir(parents=True, exist_ok=True)
        target.write_text(text, encoding='utf-8', newline='\n')
        written.append(target)
    if written and track in NPM:
        npm_folder(track)
    return written


def npm_folder(track):
    """labs/work/<track>/ with its own package.json: without it npm would install into the repository."""
    folder = WORK / track
    folder.mkdir(parents=True, exist_ok=True)
    package = folder / 'package.json'
    if not package.exists():
        package.write_text('{ "private": true, "type": "module" }\n', encoding='utf-8')
    return folder


def export(track, pattern='', docs=None):
    written = []
    for material in materials(track, pattern):
        if track in PROGRAMS:
            for number, doc in enumerate(DOCS):
                if not docs or doc in docs:
                    written += export_programs(track, material, doc, number)
            continue
        for number, doc in enumerate(DOCS):
            if docs and doc not in docs:
                continue
            for suffix, build in (('sql', build_sql), ('py', build_python)):
                if suffix == 'sql' and not TRACKS[track]['sql']:
                    continue
                text = build(track, material, doc)
                if text is None:
                    continue
                target = WORK / track / material.name / f'{number}-{doc}.{suffix}'
                target.parent.mkdir(parents=True, exist_ok=True)
                target.write_text(text, encoding='utf-8', newline='\n')
                written.append(target)
    return written


def settings():
    path = LABS / '.env'
    lines = read(path).splitlines() if path.exists() else []
    return dict(line.split('=', 1) for line in lines if '=' in line and not line.startswith('#'))


def environment(checking=False):
    # the generated files set the connection themselves; output must be UTF-8 on any system
    env = dict(os.environ, PYTHONUTF8='1')
    if checking:   # an automatic run of everything must not spend money on paid APIs
        for name in ('ANTHROPIC_API_KEY', 'ANTHROPIC_AUTH_TOKEN', 'OPENAI_API_KEY'):
            env.pop(name, None)
    return env


def is_free(port):
    with socket.socket() as probe:
        probe.settimeout(0.5)
        if probe.connect_ex(('127.0.0.1', port)) == 0:
            return False
    with socket.socket() as probe:
        try:
            probe.bind(('127.0.0.1', port))
        except OSError:
            return False
    return True


def choose_ports(track):
    """Keep the default ports; if another program holds one, take the next free port."""
    names = {'postgresql': 'learn-postgres', 'clickhouse': 'learn-ch', 'opensearch': 'learn-opensearch',
             'mssql': 'learn-mssql'}
    if track not in names or names[track] in running_containers():
        return
    values = settings()
    for variable, default in PORTS[track].items():
        port = default
        while not is_free(port):
            port += 1
        values[variable] = str(port)
        if port != default:
            print(f'Port {default} is busy on this machine: using {port} ({variable} in labs/.env).')
            if track == 'clickhouse':
                print(f'  The examples connect to {default}: stop the program that holds it.')
    (LABS / '.env').write_text(''.join(f'{k}={v}\n' for k, v in values.items()), encoding='utf-8')


def running_containers():
    result = subprocess.run(['docker', 'ps', '--format', '{{.Names}}'], capture_output=True, text=True)
    return result.stdout.split()


def python_exe():
    exe = VENV / ('Scripts/python.exe' if os.name == 'nt' else 'bin/python')
    return exe if exe.exists() else Path(sys.executable)


def command_for(path, track):
    if track in PROGRAMS:
        command = PROGRAMS[track][2]
        return [shutil.which(command[0]) or command[0], *command[1:], path.name], None
    if path.suffix == '.py':
        return [str(python_exe()), '-X', 'utf8', str(Path(__file__).resolve()), 'cells', str(path)], None
    if TRACKS[track]['sql'] == 'postgres':
        cmd = ['docker', 'exec', '-i', 'learn-postgres', 'psql', '-U', 'postgres', '-d', 'learn', '-X', '-e']
    elif TRACKS[track]['sql'] == 'mssql':
        cmd = ['docker', 'exec', '-i', 'learn-mssql', '/opt/mssql-tools18/bin/sqlcmd', '-C', '-I', '-e',
               '-S', 'localhost', '-U', 'sa', '-P', 'Learn_Passw0rd!']
    else:
        cmd = ['docker', 'exec', '-i', 'learn-ch', 'clickhouse-client', '--multiquery', '--ignore-error',
               '--echo', '--default_format', 'PrettyCompactMonoBlock']
    return cmd, read(path)


def run_limited(cmd, input=None, timeout=900, **options):
    """subprocess.run that stops the whole process tree on timeout (a venv python has a child on Windows)."""
    if input is not None:
        options['stdin'] = subprocess.PIPE
    with subprocess.Popen(cmd, start_new_session=os.name != 'nt', **options) as process:
        try:
            out, err = process.communicate(input, timeout=timeout)
        except BaseException:
            if os.name == 'nt':
                subprocess.run(['taskkill', '/F', '/T', '/PID', str(process.pid)], capture_output=True)
            else:
                os.killpg(process.pid, signal.SIGKILL)
            raise
        return subprocess.CompletedProcess(cmd, process.returncode, out, err)


def reset_integrations(pg_script):
    """Empty the neighbours of ClickHouse so that a file can be run again: PostgreSQL tables, topics, S3 objects.

    The container names are fixed, so only the lab stand is ever touched.
    """
    quiet = dict(stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL, text=True, encoding='utf-8')
    run_limited(['docker', 'exec', '-i', 'learn-postgres', 'psql', '-U', 'postgres', '-d', 'learn', '-X', '-q'],
                input=read(pg_script), **quiet)
    run_limited(['docker', 'exec', 'learn-kafka', '/opt/kafka/bin/kafka-topics.sh', '--bootstrap-server',
                 'localhost:9092', '--delete', '--topic', 'ch_.*'], **quiet)
    run_limited(['docker', 'exec', '-i', 'learn-s3', 'weed', 'shell'], input='fs.rm -rf /buckets/lab\n', **quiet)


def execute(path, track, capture=False):
    cmd, stdin = command_for(path, track)
    where = path.parent if track in PROGRAMS else None
    options = dict(cwd=where, text=True, encoding='utf-8', errors='replace', env=environment(checking=capture))
    if capture:
        options.update(stdout=subprocess.PIPE, stderr=subprocess.PIPE)
        if stdin is None:
            options['stdin'] = subprocess.DEVNULL
    limit = 180 if capture else 900
    beside = SETUP / track / f'{path.parent.name}.pg.sql'
    if path.suffix in ('.sql', '.py') and beside.exists():
        reset_integrations(beside)
    if track == 'rust':      # compile, then run
        binary = path.with_suffix('.exe' if os.name == 'nt' else '.out')
        built = run_limited([*cmd, '-o', binary.name], timeout=300, **options)
        if built.returncode:
            return built
        cmd = [str(binary)]
    return run_limited(cmd, input=stdin, timeout=limit, **options)


def run_cells(path):
    """Run a generated .py file cell by cell: print values like a REPL and go on after errors."""
    scope = {'__name__': '__main__', '__file__': str(path)}
    os.chdir(path.parent)      # files that examples create stay in labs/work/
    failed = 0
    cells = re.split(r'^# %%.*$', read(path), flags=re.M)
    for number, cell in enumerate(cells[1:], 1):
        shown = '\n'.join(line for line in cell.strip('\n').split('\n') if not line.startswith('#'))
        if 'def write_file(' in shown:
            shown = '(folder of the example project)'
        if not shown.strip():
            continue
        print(f'\n----- cell {number} -----\n{shown}\n----- result -----', flush=True)
        # one statement at a time: an error shown on purpose must not hide the lines after it
        for node in ast.parse(cell).body:
            try:
                if isinstance(node, ast.Expr):
                    value = eval(compile(ast.Expression(node.value), str(path), 'eval'), scope)
                    if value is not None:
                        print(repr(value))
                else:
                    exec(compile(ast.Module([node], []), str(path), 'exec'), scope)
            except Exception as error:
                failed += 1
                line = str(error).split('\n')[0][:200]
                print(f'ERROR cell {number}: {type(error).__name__}: {line}', flush=True)
                if os.environ.get('LAB_TRACE'):
                    traceback.print_exc()
    return failed


def errors_of(result):
    text = result.stdout + '\n' + result.stderr
    found = []
    lines = text.split('\n')
    for number, line in enumerate(lines):
        if re.match(r'Msg \d+, Level (1[1-9]|2\d)', line):
            message = lines[number + 1] if number + 1 < len(lines) else ''
            found.append(f'{line.split(",")[0]}: {message}'[:160])
        elif line.startswith('ERROR cell '):
            found.append(re.sub(r'0x[0-9a-fA-F]+', '', line)[:160])
        elif re.match(r'(psql:[^ ]* )?ERROR: ', line):
            found.append(line.split('ERROR: ', 1)[1].strip()[:160])
        elif line.startswith('Code: ') and 'DB::Exception' in line:
            name = re.findall(r'\(([A-Z_]{4,})\)', line)
            found.append(name[-1] if name else line[:160])
    if result.returncode and not found:
        meaningful = [x for x in lines if re.search(r'error|Error|panic', x)]
        found.append(f'exit code {result.returncode}: {(meaningful or lines[-2:])[0].strip()[:150]}')
    return found


def check(track, pattern, update):
    """Run every file and compare the errors with the reviewed list of intentional ones."""
    known_path = EXPECTED / f'{track}.txt'
    known = set(read(known_path).splitlines()) if known_path.exists() else set()
    seen, unexpected = [], []
    files = export(track, pattern)
    skipped, skipped_files = set(), 0
    running = running_containers()
    for path in files:
        label = path.relative_to(WORK / track).as_posix()
        variant = VARIANTS.get((track, path.parent.name))
        needed = variant[1] if variant else None
        # the single node answers on the same port, so a variant material must not run against it
        if needed and needed not in running:
            skipped.add(path.parent.name)
            skipped_files += 1
            continue
        if not variant and track == 'opensearch' and 'learn-opensearch' not in running:
            skipped.add(path.parent.name)
            skipped_files += 1
            continue
        try:
            found = errors_of(execute(path, track, capture=True))
        except subprocess.TimeoutExpired:
            found = ['TIMEOUT']
        for error in found:
            key = f'{label}: {error}'
            seen.append(key)
            if key not in known:
                unexpected.append(key)
        print(f'{"FAIL" if any(f"{label}: {e}" not in known for e in found) else "ok  "} {label}', flush=True)
    if update:
        EXPECTED.mkdir(exist_ok=True)
        kept = {k for k in known if pattern and pattern not in k.split('/')[0]}
        known_path.write_text('\n'.join(sorted(kept | set(seen))) + '\n', encoding='utf-8', newline='\n')
    for name in sorted(skipped):
        print(f'skipped {name}: python labs/lab.py up {track} {name if (track, name) in VARIANTS else ""}')
    print(f'\n{len(files) - skipped_files} files run, {len(seen)} errors, {len(unexpected)} unexpected')
    for line in unexpected:
        print('  ' + line)
    return 1 if unexpected and not update else 0


def compose(*args):
    if not shutil.which('docker'):
        sys.exit('Docker is not installed. See labs/README.en.md.')
    return subprocess.run(['docker', 'compose', '-f', str(LABS / 'compose.yaml'), *args]).returncode


def ensure_venv(track, material=''):
    if not VENV.exists():
        print('creating labs/.venv ...')
        venv.create(VENV, with_pip=True)
    wanted = [LABS / 'requirements' / f'{track}.txt']
    if material:
        wanted.append(LABS / 'requirements' / f'{track}.{material}.txt')
    for requirements in filter(Path.exists, wanted):
        subprocess.run([str(python_exe()), '-m', 'pip', 'install', '-q', '--disable-pip-version-check',
                        '-r', str(requirements)], check=True)


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument('command', choices=['up', 'down', 'export', 'run', 'check', 'shell', 'cells'])
    parser.add_argument('track', nargs='?')
    parser.add_argument('material', nargs='?', default='', help='part of the folder name, for example 05')
    parser.add_argument('doc', nargs='?', choices=DOCS)
    parser.add_argument('--update', action='store_true', help='check: accept the current errors as expected')
    args = parser.parse_args()

    if args.command == 'cells':
        sys.exit(1 if run_cells(Path(args.track)) else 0)
    if args.command == 'down':
        sys.exit(compose('--profile', '*', 'down', '-v'))
    if args.track and args.track not in TRACKS:
        sys.exit(f'Unknown track {args.track}. Available: {", ".join(TRACKS)}')

    if args.command == 'up':
        if not args.track:
            sys.exit(f'Which stack? One of: {", ".join(TRACKS)}')
        material = ''
        if args.material:
            found = [m.name for m in materials(args.track, args.material)]
            if len(found) != 1:
                sys.exit(f'"{args.material}" matches {found or "nothing"}')
            material = found[0]
        if args.track in PROGRAMS:
            if NPM.get(args.track):
                sys.exit(subprocess.run([shutil.which('npm'), 'install', '--no-fund', '--no-audit', *NPM[args.track]],
                                        cwd=npm_folder(args.track)).returncode)
            print(f'{args.track} needs only its compiler. Next: python labs/lab.py run {args.track} 01')
            return
        ensure_venv(args.track, material)
        if not TRACKS[args.track]['profile']:
            print(f'{args.track} needs no server. Next: python labs/lab.py run {args.track} 01')
            return
        profile = TRACKS[args.track]['profile']
        variant = VARIANTS.get((args.track, material))
        if args.track == 'opensearch':
            profile = variant[0] if variant else profile
            compose('--profile', '*', 'rm', '-sf', *SEARCH_NODES)
        else:
            choose_ports(args.track)
        profiles = ['--profile', profile]
        if variant and args.track == 'clickhouse':     # added to the cluster, not instead of it
            choose_ports('postgresql')
            profiles = ['--profile', 'clickhouse', '--profile', variant[0]]
        code = compose(*profiles, 'up', '-d', '--wait')
        if code == 0 and 'ch-integrations' in profiles:     # tables to query from a fresh stand
            reset_integrations(SETUP / 'clickhouse' / '13-integrations.pg.sql')
        sys.exit(code)
    if args.command == 'export':
        for track in [args.track] if args.track else TRACKS:
            files = export(track, args.material)
            print(f'{track}: {len(files)} files in {(WORK / track).relative_to(ROOT).as_posix()}/')
        return
    if not args.track:
        sys.exit('Which track?')
    if args.command == 'shell':
        if args.track not in SHELLS:
            sys.exit(f'No shell for {args.track}. Available: {", ".join(SHELLS)}')
        sys.exit(subprocess.run(['docker', 'exec', '-it', *SHELLS[args.track]]).returncode)
    if args.command == 'check':
        sys.exit(check(args.track, args.material, args.update))
    files = export(args.track, args.material, [args.doc or 'basics'])
    if not files:
        sys.exit('Nothing to run: no such material or no runnable code in this document.')
    found = sorted({m.name for m in materials(args.track, args.material)})
    if len(found) > 1:
        sys.exit('Several materials match: ' + ', '.join(found))
    variant = VARIANTS.get((args.track, found[0]))
    if variant and variant[1] not in running_containers():
        sys.exit(f'This material needs its own stand: python labs/lab.py up {args.track} {found[0]}')
    for path in files:
        print(f'=== {path.relative_to(ROOT).as_posix()}', flush=True)
        execute(path, args.track)


if __name__ == '__main__':
    main()
