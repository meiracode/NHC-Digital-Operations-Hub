
import { useState } from 'react'
import {
  Leaf,
  ScanSearch,
  Globe,
  AlertTriangle,
  ClipboardList,
  Timer,
  Download,
  Search,
  LoaderCircle,
  ShieldCheck,
  ChevronRight
} from 'lucide-react'
import {
  PieChart,
  Pie,
  Cell,
  ResponsiveContainer,
  Tooltip
} from 'recharts'

import type { AuditResult } from './types'
import './App.css'

function App() {
  const [result, setResult] = useState<AuditResult | null>(null)
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')
  const [search, setSearch] = useState('')
  const [category, setCategory] = useState('All')
  const [severity, setSeverity] = useState('All')

  // Request a real audit from the C# backend
  async function runAudit() {
    setLoading(true)
    setError('')

    try {
      const response = await fetch('/api/scan/test')

      if (!response.ok) {
        throw new Error(`Audit failed: HTTP ${response.status}`)
      }

      const data: AuditResult = await response.json()

      setResult(data)
      setCategory('All')
      setSeverity('All')
      setSearch('')
    } catch (err) {
      setError(
        err instanceof Error
          ? err.message
          : 'Unable to complete audit.'
      )
    } finally {
      setLoading(false)
    }
  }

  // Build the category dropdown dynamically
  const categories = [
    'All',
    ...new Set(
      result?.issues.map(issue => issue.category) ?? []
    )
  ]

  // Filter the issue table
  const filteredIssues = (result?.issues ?? [])
    .filter(issue => {
      const matchesCategory =
        category === 'All' ||
        issue.category === category

      const matchesSeverity =
        severity === 'All' ||
        issue.severity === severity

      const searchableText = Object.values(issue)
        .join(' ')
        .toLowerCase()

      const matchesSearch = searchableText.includes(
        search.toLowerCase()
      )

      return (
        matchesCategory &&
        matchesSeverity &&
        matchesSearch
      )
    })
    .sort((a, b) => {
      const order: Record<string, number> = {
        High: 0,
        Medium: 1,
        Low: 2
      }

      return order[a.severity] - order[b.severity]
    })

  // Data for the severity chart
  const chartData = result
    ? [
        {
          name: 'High',
          value: result.highIssues,
          color: '#C45B54'
        },
        {
          name: 'Medium',
          value: result.mediumIssues,
          color: '#D4AA59'
        },
        {
          name: 'Low',
          value: result.lowIssues,
          color: '#7B9D85'
        }
      ]
    : []

  // Export the complete audit as a CSV file
  function exportReport() {
    if (!result) return

    const headers = [
      'Scan Date',
      'Scan Status',
      'Severity',
      'Category',
      'Page URL',
      'Affected Element',
      'Finding',
      'Recommendation'
    ]

    function escapeCsv(value: string) {
      // Prevent spreadsheet formula interpretation
      const safeValue = /^[\s]*[=+\-@\t\r]/.test(value)
        ? "'" + value
        : value

      return '"' + safeValue.replace(/"/g, '""') + '"'
    }

    const rows = result.issues.map(issue => [
      result.scanDate,
      result.scanStatus,
      issue.severity,
      issue.category,
      issue.pageUrl,
      issue.affectedElement,
      issue.message,
      issue.recommendation
    ])

    const csv = [headers, ...rows]
      .map(row => row.map(escapeCsv).join(','))
      .join('\r\n')

    const blob = new Blob([csv], {
      type: 'text/csv;charset=utf-8;'
    })

    const url = URL.createObjectURL(blob)
    const link = document.createElement('a')

    link.href = url
    link.download =
      `NHC-Audit-${new Date().toISOString().slice(0, 10)}.csv`

    document.body.appendChild(link)
    link.click()
    link.remove()

    URL.revokeObjectURL(url)
  }

  return (
    <div className="app">

      {/* Application header */}
      <header className="header">
        <div className="brand">
          <div className="brand-icon">
            <Leaf size={26} />
          </div>

          <div>
            <h2>NHC</h2>
            <span>Digital Operations Hub</span>
          </div>
        </div>

        <div className="environment">
          <ShieldCheck size={17} />
          Local Development
        </div>
      </header>

      <main className="dashboard">

        {/* Dashboard introduction */}
        <section className="intro">
          <div>
            <div className="eyebrow">
              DIGITAL OPERATIONS / WEBSITE AUDIT
            </div>

            <h1>Website Health Overview</h1>

            <p>
              Identify website maintenance issues,
              improve content quality, and support
              a better customer experience.
            </p>
          </div>

          <button
            className="primary-button"
            onClick={runAudit}
            disabled={loading}
          >
            {loading
              ? <LoaderCircle className="spinner" size={20} />
              : <ScanSearch size={20} />
            }

            {loading
              ? 'Running Audit...'
              : 'Run Website Audit'}
          </button>
        </section>

        {/* Audit target and status */}
        <section className="target-bar">
          <div>
            <span className="small-label">
              AUDIT ENVIRONMENT
            </span>
            <strong>Local Test Storefront</strong>
          </div>

          <div>
            <span className="small-label">
              LAST AUDIT
            </span>
            <strong>
              {result
                ? new Date(result.scanDate).toLocaleString()
                : 'Not yet scanned'}
            </strong>
          </div>

          <div>
            <span className="small-label">
              SCAN STATUS
            </span>
            <strong className={
              loading
                ? 'status-pending'
                : result?.scanStatus === 'Completed'
                  ? 'status-good'
                  : 'status-pending'
            }>
              {loading
                ? 'In progress'
                : error
                  ? 'Request failed'
                  : result?.scanStatus ?? 'Ready'}
            </strong>
          </div>
        </section>

        {error && (
          <div className="error-banner" role="alert">
            {error}
          </div>
        )}

        {loading && (
          <div className="loading-banner" role="status">
            <LoaderCircle
              className="spinner"
              size={18}
            />
            Retrieving website content and
            checking for maintenance issues...
          </div>
        )}

        {(loading || error) && result && (
          <p className="muted">
            Displaying results from the previous audit.
          </p>
        )}

        {/* Summary cards */}
        <section className="metrics-grid">
          <Metric
            label="Pages Scanned"
            value={result?.pagesScanned ?? '—'}
            icon={<Globe size={22} />}
            description="HTML pages audited"
          />

          <Metric
            label="Total Findings"
            value={result?.totalIssues ?? '—'}
            icon={<ClipboardList size={22} />}
            description="Detected maintenance issues"
          />

          <Metric
            label="High Priority"
            value={result?.highIssues ?? '—'}
            icon={<AlertTriangle size={22} />}
            description="Issues needing attention"
            danger
          />

          <Metric
            label="Response Time"
            value={
              result
                ? `${result.responseTimeMs} ms`
                : '—'
            }
            icon={<Timer size={22} />}
            description="Initial HTTP request"
          />
        </section>

        {/* Audit overview */}
        <section className="overview-grid">

          <div className="panel">
            <h2>Issue Distribution</h2>
            <p className="muted">
              Findings grouped by priority
            </p>

            {result && result.totalIssues > 0 ? (
              <div className="chart-layout">
                <div className="chart-container">
                  <ResponsiveContainer
                    width="100%"
                    height={210}
                  >
                    <PieChart>
                      <Pie
                        data={chartData}
                        dataKey="value"
                        nameKey="name"
                        innerRadius={55}
                        outerRadius={82}
                        paddingAngle={3}
                      >
                        {chartData.map(item => (
                          <Cell
                            key={item.name}
                            fill={item.color}
                          />
                        ))}
                      </Pie>
                      <Tooltip />
                    </PieChart>
                  </ResponsiveContainer>

                  <div className="chart-center">
                    <strong>{result.totalIssues}</strong>
                    <span>Findings</span>
                  </div>
                </div>

                <div className="chart-legend">
                  {chartData.map(item => (
                    <div
                      className="legend-row"
                      key={item.name}
                    >
                      <span
                        className="legend-dot"
                        style={{ background: item.color }}
                      />
                      <span>{item.name} priority</span>
                      <strong>{item.value}</strong>
                    </div>
                  ))}
                </div>
              </div>
            ) : (
              <div className="empty-state">
                {result
                  ? 'No findings reported.'
                  : 'Run an audit to view issue distribution.'}
              </div>
            )}
          </div>

          <div className="panel">
            <h2>Audit Categories</h2>
            <p className="muted">
              Findings by maintenance area
            </p>

            <div className="category-list">
              {[
                'Broken Link',
                'SEO',
                'Accessibility',
                'Spelling'
              ].map(name => {
                const count = result?.issues.filter(
                  issue => issue.category === name
                ).length

                return (
                  <div className="category-item" key={name}>
                    <div className="category-heading">
                      <span>{name}</span>
                      <strong>{count ?? '—'}</strong>
                    </div>

                    <div className="progress-track">
                      <div
                        className="progress-fill"
                        style={{
                          width: `${
                            result && result.totalIssues > 0
                              ? (count ?? 0) /
                                result.totalIssues * 100
                              : 0
                          }%`
                        }}
                      />
                    </div>
                  </div>
                )
              })}
            </div>

            <div className="panel-note">
              Includes basic HTML accessibility
              checks and targeted spelling rules.
            </div>
          </div>
        </section>

        {/* Searchable findings table */}
        <section className="panel issues-panel">
          <div className="section-heading">
            <div>
              <h2>Detected Issues</h2>
              <p className="muted">
                Review findings and recommended actions.
              </p>
            </div>

            <button
              className="secondary-button"
              onClick={exportReport}
              disabled={!result || loading}
            >
              <Download size={17} />
              Export CSV
            </button>
          </div>

          <div className="filters">
            <div className="search-box">
              <Search size={18} />

              <input
                aria-label="Search findings"
                placeholder="Search findings..."
                value={search}
                onChange={e => setSearch(e.target.value)}
              />
            </div>

            <select
              aria-label="Filter by category"
              value={category}
              onChange={e => setCategory(e.target.value)}
            >
              {categories.map(name => (
                <option key={name} value={name}>
                  {name === 'All'
                    ? 'All Categories'
                    : name}
                </option>
              ))}
            </select>

            <select
              aria-label="Filter by priority"
              value={severity}
              onChange={e => setSeverity(e.target.value)}
            >
              <option value="All">All Priorities</option>
              <option value="High">High Priority</option>
              <option value="Medium">Medium Priority</option>
              <option value="Low">Low Priority</option>
            </select>
          </div>

          {filteredIssues.length > 0 ? (
            <div className="table-container">
              <table>
                <thead>
                  <tr>
                    <th>Priority</th>
                    <th>Category</th>
                    <th>Finding</th>
                    <th>Recommended Action</th>
                  </tr>
                </thead>

                <tbody>
                  {filteredIssues.map((issue, index) => (
                    <tr key={index}>
                      <td>
                        <span className={
                          `severity ${issue.severity.toLowerCase()}`
                        }>
                          {issue.severity}
                        </span>
                      </td>

                      <td>{issue.category}</td>

                      <td>
                        <strong>{issue.message}</strong>

                        <details>
                          <summary>View affected element</summary>
                          <p>{issue.affectedElement}</p>
                          <p>Source: {issue.pageUrl}</p>
                        </details>
                      </td>

                      <td>
                        <div className="recommendation">
                          <ChevronRight size={16} />
                          <span>{issue.recommendation}</span>
                        </div>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          ) : (
            <div className="empty-state">
              <ScanSearch size={32} />
              <p>
                {result
                  ? 'No findings match the current filters.'
                  : 'Run your first website audit to get started.'}
              </p>
            </div>
          )}

          {result && (
            <div className="table-footer">
              Showing {filteredIssues.length} of{' '}
              {result.totalIssues} findings
            </div>
          )}
        </section>

        <footer>
          <span>NHC Digital Operations Hub · Version 1.0</span>
          <span>
            Proof of concept — local test data only
          </span>
        </footer>
      </main>
    </div>
  )
}

interface MetricProps {
  label: string
  value: string | number
  icon: React.ReactNode
  description: string
  danger?: boolean
}

function Metric({
  label,
  value,
  icon,
  description,
  danger
}: MetricProps) {
  return (
    <div className="metric-card">
      <div className="metric-heading">
        <span>{label}</span>
        <div className={
          `metric-icon ${danger ? 'danger-icon' : ''}`
        }>
          {icon}
        </div>
      </div>

      <div className={
        `metric-value ${danger ? 'danger-text' : ''}`
      }>
        {value}
      </div>

      <p>{description}</p>
    </div>
  )
}

export default App
