import type { Lang } from './sidebar.mts'

// Track groups for the navigation menu. Keep in sync with the tables in README.ru.md / README.en.md.
export const trackGroups: { title: Record<Lang, string>; tracks: string[] }[] = [
  { title: { ru: 'Computer Science', en: 'Computer Science' }, tracks: ['algorithms', 'computer-architecture', 'operating-systems', 'networks', 'theory-of-computation', 'compilers'] },
  { title: { ru: '.NET', en: '.NET' }, tracks: ['csharp', 'aspnet-core', 'blazor', 'unity'] },
  { title: { ru: 'Языки', en: 'Languages' }, tracks: ['python', 'javascript', 'typescript', 'golang', 'rust'] },
  { title: { ru: 'Фронтенд', en: 'Frontend' }, tracks: ['react', 'rxjs', 'angular'] },
  { title: { ru: 'Данные и сообщения', en: 'Data and messaging' }, tracks: ['postgresql', 'mssql', 'opensearch', 'redis', 'rabbitmq', 'kafka', 'clickhouse'] },
  { title: { ru: 'Инфраструктура и DevOps', en: 'Infrastructure and DevOps' }, tracks: ['linux', 'git', 'docker', 'kubernetes', 'cicd', 'cloud', 'observability'] },
  { title: { ru: 'Архитектура', en: 'Architecture' }, tracks: ['software-design', 'system-design'] },
  { title: { ru: 'Безопасность', en: 'Security' }, tracks: ['cryptography', 'application-security', 'infrastructure-security'] },
  { title: { ru: 'ИИ', en: 'AI' }, tracks: ['llm', 'claude'] },
]

// A track missing from the groups still has to be reachable from the menu.
export function groupTracks(tracks: string[], lang: Lang) {
  const grouped = new Set(trackGroups.flatMap((g) => g.tracks))
  const other = { title: { ru: 'Другое', en: 'Other' }, tracks: tracks.filter((t) => !grouped.has(t)) }
  return [...trackGroups, other]
    .map((g) => ({ title: g.title[lang], tracks: g.tracks.filter((t) => tracks.includes(t)) }))
    .filter((g) => g.tracks.length)
}
