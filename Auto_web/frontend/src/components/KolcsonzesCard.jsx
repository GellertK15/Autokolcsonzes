// src/components/KolcsonzesCard.js
import React from "react";

const KolcsonzesCard = ({ kolcsonzes }) => {
  const { ugyfel, automarka, automodell, napi_dij, mettol, meddig } = kolcsonzes;

  return (
    <div className="kolcsonzes-card">
      <h3>{ugyfel} – {automarka} {automodell}</h3>
      <p>Kölcsönzés időtartama: {mettol} – {meddig}</p>
      <p>Fizetendő díj: {napi_dij} Ft/nap</p>
    </div>
  );
};

export default KolcsonzesCard;