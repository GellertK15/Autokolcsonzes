import { useState } from "react";
import { addKolcsonzes  } from "../api/api";

export default function UjKolcsonzesPage() {
  const [data, setData] = useState({ auto_id: "", kolcsonzo_id: "", ugyfel_id: "", mettol: "", meddig: "" });
  const [message, setMessage] = useState("");

  const handleChange = (e) => setData({ ...data, [e.target.name]: e.target.value });

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      const res = await addKolcsonzes(data);
      setMessage(`Sikeres kölcsönzés, ID: ${res.id}`);
    } catch (err) {
      setMessage(err.message);
    }
  };

  return (
    <div>
      <h2>Új kölcsönzés</h2>
      <form onSubmit={handleSubmit}>
        <input name="auto_id" placeholder="Autó ID" onChange={handleChange} />
        <input name="kolcsonzo_id" placeholder="Kölcsönző ID" onChange={handleChange} />
        <input name="ugyfel_id" placeholder="Ügyfél ID" onChange={handleChange} />
        <input name="mettol" type="date" onChange={handleChange} />
        <input name="meddig" type="date" onChange={handleChange} />
        <button type="submit">Hozzáadás</button>
      </form>
      {message && <p>{message}</p>}
    </div>
  );
}