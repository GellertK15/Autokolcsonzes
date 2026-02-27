import express from "express";
import db from '../config/db.js';

const router = express.Router();

router.get('/', async (req, res) => {
    try {
        const [rows] = await db.query(`
            SELECT k.id AS kolcsonzes_szama, u.nev AS ugyfel, a.rendszam, a.automarka, a.automodell, a.napi_dij, k.mettol, k.meddig
            FROM Kolcsonzes k
            JOIN Auto a ON k.auto_id = a.id
            JOIN Ugyfel u ON k.ugyfel_id = u.id
        `);
        res.json(rows);
    } catch (err) {
        console.error(err);   
        res.status(500).json({ error: err.message });
    }
});

router.get('/:id', async (req, res) => {
    try {
        const [rows] = await db.query(`
            SELECT k.id AS kolcsonzes_szama, u.nev AS ugyfel, a.rendszam, a.automarka, a.automodell, a.napi_dij, k.mettol, k.meddig
            FROM Kolcsonzes k
            JOIN Auto a ON k.auto_id = a.id
            JOIN Ugyfel u ON k.ugyfel_id = u.id
            WHERE k.id = ?
        `, [req.params.id]);
        if (rows.length === 0) return res.status(404).json({ error: 'Kölcsönzés nem található' });
        res.json(rows[0]);
    } catch (err) {
        res.status(500).json({ error: err.message });
    }
});

router.get('/ugyfel/:nev', async (req, res) => {
    try {
        const nev = req.params.nev;
        const [rows] = await db.query(`
            SELECT k.id AS kolcsonzes_szama, u.nev AS ugyfel, a.rendszam, a.automarka, a.automodell, a.napi_dij, k.mettol, k.meddig
            FROM Kolcsonzes k
            JOIN Auto a ON k.auto_id = a.id
            JOIN Ugyfel u ON k.ugyfel_id = u.id
            WHERE u.nev = ?
        `, [nev]);
        res.json(rows);
    } catch (err) {
        res.status(500).json({ error: err.message });
    }
});

router.post('/', async (req, res) => {
    const { auto_id, kolcsonzo_id, ugyfel_id, mettol, meddig } = req.body;

    if (!auto_id || !kolcsonzo_id || !ugyfel_id || !mettol || !meddig) {
        return res.status(400).json({ error: 'Hiányzó adatok' });
    }

    try {
        const [result] = await db.query(
            'INSERT INTO Kolcsonzes (auto_id, kolcsonzo_id, ugyfel_id, mettol, meddig) VALUES (?, ?, ?, ?, ?)',
            [auto_id, kolcsonzo_id, ugyfel_id, mettol, meddig]
        );
        res.status(201).json({ id: result.insertId });
    } catch (err) {
        res.status(500).json({ error: err.message });
    }
});

export default router;