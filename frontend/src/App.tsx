import './App.css'

import { useEffect, useState } from 'react'
import { Heading } from './Heading'
import { BowlerTable } from './BowlerTable'
import { NavBar } from './NavBar'

// ---------------------------------------------------------------------------
// TypeScript interface that mirrors the shape of the data returned by the
// ASP.NET backend (/api/bowlers).
// ---------------------------------------------------------------------------
// This matches the C# BowlerDto record:
// - FirstName
// - MiddleInitial
// - LastName
// - TeamName
// - Address
// - City
// - State
// - Zip
// - PhoneNumber
export interface Bowler {
  firstName: string
  middleInitial: string | null
  lastName: string
  teamName: string
  address: string
  city: string
  state: string
  zip: string
  phoneNumber: string
}

function App() {
  // -------------------------------------------------------------------------
  // React state: stores the list of bowlers returned from the backend API.
  // -------------------------------------------------------------------------
  const [bowlers, setBowlers] = useState<Bowler[]>([])

  // Simple state flags so we can show the user what is happening.
  const [isLoading, setIsLoading] = useState<boolean>(true)
  const [error, setError] = useState<string | null>(null)

  // -------------------------------------------------------------------------
  // useEffect:
  // Runs once after the first render to fetch bowler data from the API.
  // -------------------------------------------------------------------------
  useEffect(() => {
    // Immediately-invoked async function expression (IIFE) so we can use
    // async/await inside useEffect without making the effect callback itself
    // async (React discourages that).
    ;(async () => {
      try {
        setIsLoading(true)
        setError(null)

        // Because Vite is configured with a dev server proxy (vite.config.ts),
        // this relative URL will be forwarded to
        //   http://localhost:5096/api/bowlers
        // where the ASP.NET API is running.
        const response = await fetch('/api/bowlers')

        if (!response.ok) {
          // If we get a non-2xx status code, throw so it is handled below.
          throw new Error(`Request failed with status ${response.status}`)
        }

        // Parse the JSON body into our strongly-typed Bowler[] shape.
        const data: Bowler[] = await response.json()
        setBowlers(data)
      } catch (err) {
        // Very small error handler just to show something useful in the UI.
        console.error(err)
        setError('Unable to load bowler data from the server.')
      } finally {
        setIsLoading(false)
      }
    })()
  }, [])

  return (
    <div className="page-root" id="home">
      {/* Global navigation bar with a simple Home link. */}
      <NavBar />

      <main className="app-container">
        {/* Heading component that explains what the page is about. */}
        <Heading />

        {/* Small status/readability section above the table. */}
        {isLoading && <p className="status-message">Loading bowlers...</p>}
        {error && <p className="status-message error">{error}</p>}

        {/* Only render the table once we have successfully loaded some data. */}
        {!isLoading && !error && <BowlerTable bowlers={bowlers} />}
      </main>
    </div>
  )
}

export default App
