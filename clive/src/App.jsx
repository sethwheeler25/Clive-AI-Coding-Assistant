import { useState } from 'react'
//import reactLogo from './assets/react.svg'
//import viteLogo from '/vite.svg'
import './App.css'
import { analyzeCode, checkHealth } from './services/api'

function App() {
  const [code, setCode] = useState('// paste code here')
  const [result, setResult] = useState(null)
  const [health, setHealth] = useState(null)

  return (
    <>
    {/*
      <div>
        <a href="https://vite.dev" target="_blank">
          <img src={viteLogo} className="logo" alt="Vite logo" />
        </a>
        <a href="https://react.dev" target="_blank">
          <img src={reactLogo} className="logo react" alt="React logo" />
        </a>
      </div>
    */}
          <h2>Clive - Your Personal Coding Assistant</h2>
      <h2>What's on the Agenda today?</h2>
      <div className="card">
        <div style={{ marginTop: 16 }}>
          <textarea value={code} onChange={e => setCode(e.target.value)} rows={8} style={{ width: '100%' }} />
          <div style={{ marginTop: 8 }}>
            <button onClick={async () => {
              try {
                const r = await analyzeCode(code)
                // store plain text analysis for direct display on the UI
                setResult(r?.analysis ?? JSON.stringify(r))
              } catch (e) {
                setResult(String(e))
              }
            }}>Analyze</button>
            <button style={{ marginLeft: 8 }} onClick={async () => {
              try {
                const h = await checkHealth()

                // Normalize response into a friendly string
                if (typeof h === 'string') {
                  setHealth(h)
                } else if (h?.status) {
                  const status = h.status
                  const message = h.message ?? ''
                  const modelCount = h.modelCount ?? (h.models ? h.models.length : undefined)
                  const models = h.models ? (Array.isArray(h.models) ? h.models.join(', ') : String(h.models)) : undefined

                  let friendly = `${status.toUpperCase()} - ${message}`
                  if (modelCount !== undefined) friendly += `\nModels available: ${modelCount}`
                  if (models) friendly += `\nExample models: ${models}`

                  setHealth(friendly)
                } else {
                  setHealth(JSON.stringify(h))
                }
              } catch (e) {
                // provide extra guidance for common errors
                const err = String(e)
                const guidance = err.includes('ECONNREFUSED')
                  ? 'Cannot reach backend at the configured URL. Make sure the Coding Assistant backend is running.'
                  : err
                setHealth(guidance)
              }
            }}>Health</button>
          </div>
        </div>
        <p>
                  {/* Edit <code>src/App.jsx</code> and save to test HMR */}
        </p>
      </div>
      <div style={{ marginTop: 16 }}>
        <h3>Result</h3>
        <pre style={{ whiteSpace: 'pre-wrap' }}>{result ? result : 'No result'}</pre>
        <h3>Health</h3>
        <pre>{health ? health : 'Unknown'}</pre>
      </div>
      <p>
        Powered by Gemma3
      </p>
    </>
  )
}

export default App
