import { useEffect, useState } from "react";
import { getKolcsonzesek } from "../api/api";
import KolcsonzesCard from "../components/KolcsonzesCard";

export default function KolcsonzesekPage() {
  const [kolcsonzesek, setKolcsonzesek] = useState([]);
  const [filter, setFilter] = useState("");
  const [error, setError] = useState(null);

  useEffect(() => {
    getKolcsonzesek()
      .then(data => setKolcsonzesek(Array.isArray(data) ? data : []))
      .catch(err => setError(err.message));
  }, []);

  const filtered = kolcsonzesek.filter(k => k.ugyfel.toLowerCase().includes(filter.toLowerCase()));

  if (error) return <p>{error}</p>;

  return (
    <div>
      <h2>Kölcsönzések</h2>
      <input
        type="text"
        placeholder="Ügyfél neve"
        value={filter}
        onChange={(e) => setFilter(e.target.value)}
      />
      <div className="grid">
        {filtered.map(k => (
          <KolcsonzesCard key={k.kolcsonzes_szama} kolcsonzes={k} />
        ))}
      </div>
    </div>
  );
}