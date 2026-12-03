
export interface AuditIssue {
  category: string
  severity: string
  pageUrl: string
  affectedElement: string
  message: string
  recommendation: string
}

export interface AuditResult {
  targetUrl: string
  scanDate: string
  scanStatus: string
  pagesScanned: number
  httpStatusCode: number | null
  responseTimeMs: number
  issues: AuditIssue[]
  totalIssues: number
  highIssues: number
  mediumIssues: number
  lowIssues: number
}
