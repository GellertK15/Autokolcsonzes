export const getAutok = async () => {
    const res = await fetch('/autok'); 
    if (!res.ok) throw new Error('Hiba a fetch-nél');
    const data = await res.json();
    return Array.isArray(data) ? data : [];
  };
  
  export const getAutokByRendszam = async (rendszam) => {
    const res = await fetch(`/autok/${rendszam}`);
    if (!res.ok) throw new Error('Hiba a fetch-nél');
    return res.json();
  };
  
  // Ügyfelek
  export const getUgyfelek = async () => {
    const res = await fetch('/ugyfel');
    if (!res.ok) throw new Error('Hiba a fetch-nél');
    const data = await res.json();
    return Array.isArray(data) ? data : [];
  };
  
  export const getUgyfelByNev = async (nev) => {
    const res = await fetch(`/ugyfel/${nev}`);
    if (!res.ok) throw new Error('Hiba a fetch-nél');
    return res.json();
  };
  
  // Kölcsönzések
  export const getKolcsonzesek = async () => {
    const res = await fetch('/kolcsonzesek');
    if (!res.ok) throw new Error('Hiba a fetch-nél');
    const data = await res.json();
    return Array.isArray(data) ? data : [];
  };
  
  export const getKolcsonzesekByUgyfel = async (nev) => {
    const res = await fetch(`/kolcsonzesek/ugyfel/${nev}`);
    if (!res.ok) throw new Error('Hiba a fetch-nél');
    const data = await res.json();
    return Array.isArray(data) ? data : [];
  };
  
  export const addKolcsonzes = async (data) => {
    const res = await fetch('/kolcsonzesek', {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(data),
    });
    if (!res.ok) throw new Error('Hiba a fetch-nél');
    return res.json();
  };