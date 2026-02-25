export async function analyzeCode(code, language = 'csharp', analysisType = 'review') {
  const res = await fetch('/api/CodeAssistant/analyze', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ code, language, analysisType }),
  })

  if (!res.ok) {
    const text = await res.text()
    throw new Error(text || `API error ${res.status}`)
  }

  return await res.json()
}

export async function checkHealth() {
  const res = await fetch('/api/CodeAssistant/health')
  const text = await res.text()

  if (!res.ok) {
    // try to extract a useful message from JSON, fall back to raw text
    try {
      const json = JSON.parse(text)
      const msg = json?.message ?? JSON.stringify(json)
      throw new Error(msg)
    } catch {
      throw new Error(text || `health check failed (${res.status})`)
    }
  }

  // return parsed JSON when possible, otherwise return raw text
  try {
    return JSON.parse(text)
  } catch {
    return text
  }
}
