import { Link } from 'react-router-dom';

export default function SearchPage() {
  return (
    <div>
      <h2>Search</h2>
      <div className="grid">
        <Link to="/flights" className="card" style={{ textDecoration: 'none', color: 'inherit' }}>
          <h3>Flights</h3>
          <p className="muted">Search flights between airports.</p>
        </Link>
        <Link to="/hotels" className="card" style={{ textDecoration: 'none', color: 'inherit' }}>
          <h3>Hotels</h3>
          <p className="muted">Find hotels by city and dates.</p>
        </Link>
        <Link to="/cars" className="card" style={{ textDecoration: 'none', color: 'inherit' }}>
          <h3>Cars</h3>
          <p className="muted">Rent a car from your arrival airport.</p>
        </Link>
        <Link to="/chat" className="card" style={{ textDecoration: 'none', color: 'inherit' }}>
          <h3>Chat with Orchestrator</h3>
          <p className="muted">Let the AI plan and book the whole trip.</p>
        </Link>
      </div>
    </div>
  );
}