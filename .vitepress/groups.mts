import type { Lang } from './sidebar.mts'

// Track groups for the navigation menu. Keep in sync with the tables in README.ru.md / README.en.md.
export const trackGroups: { title: Record<Lang, string>; tracks: string[] }[] = [
  { title: { ru: 'Computer Science', en: 'Computer Science' }, tracks: ['algorithms', 'computer-architecture', 'operating-systems', 'networks', 'theory-of-computation', 'compilers'] },
  { title: { ru: '.NET', en: '.NET' }, tracks: ['csharp', 'aspnet-core', 'entity-framework-core', 'blazor', 'unity'] },
  { title: { ru: 'Языки', en: 'Languages' }, tracks: ['python', 'javascript', 'typescript', 'react', 'rxjs', 'angular', 'golang', 'rust'] },
  { title: { ru: 'Реляционные базы данных', en: 'Relational databases' }, tracks: ['sql', 'postgresql', 'mssql', 'oracle', 'plsql', 'databases-internals'] },
  { title: { ru: 'NoSQL и аналитика', en: 'NoSQL and analytics' }, tracks: ['mongodb', 'redis', 'opensearch', 'clickhouse'] },
  { title: { ru: 'Сообщения и API', en: 'Messaging and APIs' }, tracks: ['kafka', 'rabbitmq', 'grpc-and-protobuf'] },
  { title: { ru: 'Инфраструктура и DevOps', en: 'Infrastructure and DevOps' }, tracks: ['linux', 'git', 'docker', 'kubernetes', 'cicd', 'cloud', 'observability'] },
  { title: { ru: 'Архитектура', en: 'Architecture' }, tracks: ['software-design', 'system-design', 'distributed-systems', 'testing'] },
  { title: { ru: 'Безопасность', en: 'Security' }, tracks: ['cryptography', 'application-security', 'identity', 'infrastructure-security'] },
  { title: { ru: 'ИИ', en: 'AI' }, tracks: ['llm', 'claude'] },
]

// A child track is shown inside its parent track: keep it right after the parent in its group.
export const parentTrack: Record<string, string> = {
  'aspnet-core': 'csharp', 'entity-framework-core': 'csharp', blazor: 'csharp', unity: 'csharp',
  typescript: 'javascript', react: 'javascript', rxjs: 'javascript', angular: 'javascript',
  plsql: 'oracle',
  claude: 'llm',
}

// Groups that are a technology of their own: their name is shown before the track name in the header.
const umbrellaGroups = ['.NET']
export const umbrellaOf = (track: string) =>
  trackGroups.find((g) => umbrellaGroups.includes(g.title.en) && g.tracks.includes(track))?.title.en

// A track missing from the groups still has to be reachable from the menu.
export function groupTracks(tracks: string[], lang: Lang) {
  const grouped = new Set(trackGroups.flatMap((g) => g.tracks))
  const other = { title: { ru: 'Другое', en: 'Other' }, tracks: tracks.filter((t) => !grouped.has(t)) }
  return [...trackGroups, other]
    .map((g) => ({ title: g.title[lang], tracks: g.tracks.filter((t) => tracks.includes(t)) }))
    .filter((g) => g.tracks.length)
}
