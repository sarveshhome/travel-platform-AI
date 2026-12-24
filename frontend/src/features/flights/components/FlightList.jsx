import { useEffect, useState } from 'react';
import { flightApi } from '../api/flightApi';
import { FlightCard } from './FlightCard';

export function FlightList({ query }) {
  const [flights, setFlights] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  useEffect(() => {
    if (!query?.origin || !query?.destination) return;
    setLoading(true);
    setError(null);
    flightApi.search(query)
      .then((data) => setFlights(data || []))
      .catch((e) => setError(e.message))
      .finally(() => setLoading(false));
  }, [query]);

  if (loading) return <p>Searching flights…</p>;
  if (error)   return <p role="alert">Flight search failed: {error}</p>;
  if (!flights.length) return <p>No flights found.</p>;

  return (
    <ul className="flight-list">
      {flights.map((f) => <FlightCard key={f.flightId} flight={f} />)}
    </ul>
  );
}