import './App.css'

// ---------------------------------------------------------------------------
// Simple navigation bar for the Bowling League site.
// ---------------------------------------------------------------------------
// For this assignment we only need a single "Home" link that scrolls the user
// back to the top of the main page, but the structure here would allow you to
// easily add more links or pages later.
export function NavBar() {
  return (
    <nav className="navbar">
      <div className="navbar-inner">
        {/* Brand / site title on the left side of the bar. */}
        <div className="navbar-brand">Bowling League</div>

        {/* Simple anchor that takes the user to the top of the main content. */}
        <a href="#home" className="navbar-link">
          Home
        </a>
      </div>
    </nav>
  )
}

