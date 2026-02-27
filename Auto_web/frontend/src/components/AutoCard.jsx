import React from "react";

const AutoCard = ({ auto, onKolcsonzes }) => { 
  return (
    <div className="auto-card">
      <h3>{auto.automarka} {auto.automodell}</h3>
      <p>Rendszám: {auto.rendszam}</p>
      <p>Napi díj: {auto.napi_dij} Ft</p>
      <button onClick={() => onKolcsonzes(auto)}>Kölcsönzés</button>
    </div>
  );
};

export default AutoCard;