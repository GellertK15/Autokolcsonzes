import React, { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import { getAutok } from "../api/api.js";
import AutoCard from "../components/AutoCard";

const AutokPage = () => {
  const [autok, setAutok] = useState([]);
  const navigate = useNavigate();

  useEffect(() => {
    getAutok().then(setAutok).catch(console.error);
  }, []);

  const handleKolcsonzes = (auto) => {
    navigate("/ujkolcsonzes", { state: { auto } });
  };

  return (
    <div>
      <h1>Autók</h1>
      <div className="auto-list">
        {autok.map((auto) => (
          <AutoCard
            key={auto.rendszam}
            auto={auto}
            onKolcsonzes={handleKolcsonzes} 
          />
        ))}
      </div>
    </div>
  );
};

export default AutokPage;