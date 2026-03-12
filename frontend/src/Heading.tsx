import './App.css'

// ---------------------------------------------------------------------------
// Simple, reusable heading component.
// ---------------------------------------------------------------------------
// This component only focuses on explaining what the page is about.
// It does not know anything about how data is loaded or displayed; it just
// renders a nicely formatted title and subtitle at the top of the page.
export function Heading() {
  return (
    <header className="heading">
      <h1 className="heading-title">Bowling League – Team Bowlers</h1>
      <p className="heading-subtitle">
        This page lists all bowlers who are currently on the Marlins or Sharks
        teams, including their team, address, city, state, zip code, and phone
        number.
      </p>
    </header>
  )
}

