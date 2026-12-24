import { useState } from 'react';
import { carApi } from './api/carApi';

export default function CarsPage() {
  const [pickupLocation, setPickupLocation] = useState('LHR');
  const [dropoffLocation, setDropoffLocation] = useState('LHR');
  const [pickupDate, setPickupDate] = useState('2025-05-01');
  const [dropoffDate, setDropoffDate] = useState('2025-05-05');
  const [cars, setCars] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  const search = async (e) => {
    e.preventDefault();
    setLoading(true);
    setError(null);
    try {
      const data = await carApi.search({
        pickupLocation, dropoffLocation, pickupDate, dropoffDate
      });
      setCars(Array.isArray(data) ? data : []);
    } catch (err) {
      setError(err.message || 'Search failed');
      setCars([]);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div>
      <h2>Cars</h2>
      <form className="form-row" onSubmit={search}>
        <input value={pickupLocation} onChange={(e) => setPickupLocation(e.target.value)} placeholder="Pickup" />
        <input value={dropoffLocation} onChange={(e) => setDropoffLocation(e.target.value)} placeholder="Dropoff" />
        <input type="date" value={pickupDate} onChange={(e) => setPickupDate(e.target.value)} />
        <input type="date" value={dropoffDate} onChange={(e) => setDropoffDate(e.target.value)} />
        <button type="submit" disabled={loading}>{loading ? 'Searching…' : 'Search'}</button>
      </form>

      {error && <div className="error">{error}</div>}
      {!loading && !error && cars.length === 0 && (
        <p className="muted">No cars yet. Run a search.</p>
      )}

      <div className="grid">
        {cars.map((c) => (
          <div key={c.carId} className="card">
            <h3>{c.model}</h3>
            <p>{c.category} · {c.supplier}</p>
            <p className="muted">{c.pickupLocation} → {c.dropoffLocation}</p>
            <p><strong>{c.dailyRate} {c.currency}</strong> / day</p>
            <p className="muted">Units: {c.unitsAvailable}</p>
          </div>
        ))}
      </div>
    </div>
  );
}