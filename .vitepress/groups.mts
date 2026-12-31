import type { Lang } from './sidebar.mts'

// Track groups for the navigation menu. Keep in sync with the tables in README.ru.md / README.en.md.
export const trackGroups: { title: Record<Lang, string>; tracks: string[] }[] = [
  { title: { ru: 'Computer Science', en: 'Computer Science' }, tracks: ['algorithms', 'computer-architecture', 'operating-systems', 'networks', 'theory-of-computation', 'compilers'] },
  { title: { ru: 'Языки', en: 'Languages' }, tracks: ['csharp', 'dotnet-internals', 'roslyn', 'dotnet-ai', 'aspnet-core', 'entity-framework-core', 'blazor', 'unity', 'wpf', 'winforms', 'web-platform', 'javascript', 'typescript', 'react', 'rxjs', 'angular', 'vue', 'python', 'django', 'fastapi', 'sqlalchemy', 'numpy', 'pandas', 'golang', 'go-concurrency', 'go-web', 'go-databases', 'go-microservices', 'kubernetes-operators', 'rust', 'rust-async', 'rust-web', 'rust-databases', 'rust-cli', 'rust-systems', 'rust-wasm', 'rust-embedded'] },
  { title: { ru: 'Реляционные базы данных', en: 'Relational databases' }, tracks: ['sql', 'postgresql', 'mssql', 'oracle', 'plsql', 'databases-internals'] },
  { title: { ru: 'NoSQL и аналитика', en: 'NoSQL and analytics' }, tracks: ['mongodb', 'redis', 'opensearch', 'clickhouse', 'data-engineering'] },
  { title: { ru: 'Сообщения и API', en: 'Messaging and APIs' }, tracks: ['rest', 'kafka', 'rabbitmq', 'grpc-and-protobuf', 'graphql'] },
  { title: { ru: 'Инфраструктура и DevOps', en: 'Infrastructure and DevOps' }, tracks: ['linux', 'powershell', 'git', 'docker', 'kubernetes', 'terraform', 'cicd', 'cloud', 'observability'] },
  { title: { ru: 'Архитектура', en: 'Architecture' }, tracks: ['software-design', 'system-design', 'distributed-systems', 'microservices', 'testing'] },
  { title: { ru: 'Безопасность', en: 'Security' }, tracks: ['cryptography', 'application-security', 'identity', 'infrastructure-security'] },
  { title: { ru: 'ИИ', en: 'AI' }, tracks: ['machine-learning', 'llm', 'claude'] },
]

// A child track is shown inside its parent track: keep it right after the parent in its group.
export const parentTrack: Record<string, string> = {
  'dotnet-internals': 'csharp', roslyn: 'csharp', 'dotnet-ai': 'csharp',
  'aspnet-core': 'csharp', 'entity-framework-core': 'csharp', blazor: 'csharp', unity: 'csharp', wpf: 'csharp', winforms: 'csharp',
  typescript: 'javascript', react: 'javascript', rxjs: 'javascript', angular: 'javascript', vue: 'javascript',
  plsql: 'oracle',
  claude: 'llm',
  django: 'python', fastapi: 'python', sqlalchemy: 'python', pandas: 'python', numpy: 'python',
  'go-web': 'golang', 'go-databases': 'golang', 'kubernetes-operators': 'golang', 'go-concurrency': 'golang', 'go-microservices': 'golang',
  'rust-async': 'rust', 'rust-web': 'rust', 'rust-databases': 'rust', 'rust-cli': 'rust', 'rust-systems': 'rust', 'rust-wasm': 'rust', 'rust-embedded': 'rust',
}

// A track missing from the groups still has to be reachable from the menu.
export function groupTracks(tracks: string[], lang: Lang) {
  const grouped = new Set(trackGroups.flatMap((g) => g.tracks))
  const other = { title: { ru: 'Другое', en: 'Other' }, tracks: tracks.filter((t) => !grouped.has(t)) }
  return [...trackGroups, other]
    .map((g) => ({ title: g.title[lang], tracks: g.tracks.filter((t) => tracks.includes(t)) }))
    .filter((g) => g.tracks.length)
}
