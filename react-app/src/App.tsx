import { useEffect, useMemo, useState } from 'react'
import type { Repo } from './types'
import './App.css'

type SortKey = 'name' | 'stars' | 'lastUpdated' | 'primaryLanguage'
type SortDir = 'asc' | 'desc'

export default function App() {
  const [repos, setRepos] = useState<Repo[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [search, setSearch] = useState('')
  const [sortKey, setSortKey] = useState<SortKey>('stars')
  const [sortDir, setSortDir] = useState<SortDir>('desc')
  const [expanded, setExpanded] = useState<Set<number>>(new Set())

  useEffect(() => {
    fetch('/repos.json')
      .then((res) => {
        if (!res.ok) throw new Error('Failed to load repos')
        return res.json()
      })
      .then((data: Repo[]) => setRepos(Array.isArray(data) ? data : []))
      .catch((e) => setError(e instanceof Error ? e.message : 'Unknown error'))
      .finally(() => setLoading(false))
  }, [])

  const filtered = useMemo(() => {
    if (!search.trim()) return repos
    const q = search.trim().toLowerCase()
    return repos.filter(
      (r) =>
        r.name.toLowerCase().includes(q) ||
        (r.description && r.description.toLowerCase().includes(q)) ||
        (r.primaryLanguage && r.primaryLanguage.toLowerCase().includes(q))
    )
  }, [repos, search])

  const sorted = useMemo(() => {
    const arr = [...filtered]
    arr.sort((a, b) => {
      let cmp = 0
      switch (sortKey) {
        case 'name':
          cmp = a.name.localeCompare(b.name)
          break
        case 'stars':
          cmp = a.stars - b.stars
          break
        case 'lastUpdated':
          cmp = new Date(a.lastUpdated).getTime() - new Date(b.lastUpdated).getTime()
          break
        case 'primaryLanguage':
          cmp = (a.primaryLanguage || '').localeCompare(b.primaryLanguage || '')
          break
        default:
          return 0
      }
      return sortDir === 'asc' ? cmp : -cmp
    })
    return arr
  }, [filtered, sortKey, sortDir])

  const toggleExpand = (i: number) => {
    setExpanded((prev) => {
      const next = new Set(prev)
      if (next.has(i)) next.delete(i)
      else next.add(i)
      return next
    })
  }

  if (loading) return <div className="status">Loading repositories…</div>
  if (error) return <div className="status error">Error: {error}</div>

  return (
    <div className="app">
      <h1>GitHub Top Repositories</h1>
      <p className="subtitle">Data from the console app (repos.json)</p>

      <div className="controls">
        <input
          type="text"
          placeholder="Search by name, description, or language…"
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          className="search"
          aria-label="Search repositories"
        />
        <div className="sort">
          <label>
            Sort by
            <select
              value={sortKey}
              onChange={(e) => setSortKey(e.target.value as SortKey)}
              aria-label="Sort by"
            >
              <option value="stars">Stars</option>
              <option value="name">Name</option>
              <option value="lastUpdated">Last updated</option>
              <option value="primaryLanguage">Language</option>
            </select>
          </label>
          <button
            type="button"
            onClick={() => setSortDir((d) => (d === 'asc' ? 'desc' : 'asc'))}
            className="sort-dir"
            aria-label={sortDir === 'asc' ? 'Ascending' : 'Descending'}
          >
            {sortDir === 'asc' ? '↑ Asc' : '↓ Desc'}
          </button>
        </div>
      </div>

      {sorted.length === 0 ? (
        <div className="status">No repositories match your search.</div>
      ) : (
        <ul className="repo-list">
          {sorted.map((repo, i) => (
            <li key={`${repo.name}-${repo.repositoryUrl}`} className="repo-card">
              <button
                type="button"
                className="repo-header"
                onClick={() => toggleExpand(i)}
                aria-expanded={expanded.has(i)}
              >
                <span className="repo-name">{repo.name}</span>
                <span className="repo-meta">
                  ★ {repo.stars}
                  {repo.primaryLanguage && (
                    <span className="lang">{repo.primaryLanguage}</span>
                  )}
                </span>
                <span className="expand-icon">{expanded.has(i) ? '−' : '+'}</span>
              </button>
              {expanded.has(i) && (
                <div className="repo-details">
                  {repo.description && (
                    <p className="description">{repo.description}</p>
                  )}
                  <p className="updated">Updated: {repo.lastUpdated}</p>
                  <a
                    href={repo.repositoryUrl}
                    target="_blank"
                    rel="noopener noreferrer"
                    className="link"
                  >
                    Open on GitHub →
                  </a>
                </div>
              )}
            </li>
          ))}
        </ul>
      )}
    </div>
  )
}
