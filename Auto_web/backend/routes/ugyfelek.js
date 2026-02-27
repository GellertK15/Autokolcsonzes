import express from "express";
import db from '../config/db.js';

const router = express.Router();

router.get('/', async (req, res) => {
    try {
        const [rows] = await db.query('SELECT nev, email FROM Ugyfel');
        res.json(rows);
    } catch (err) {
        res.status(500).json({ error: err.message });
    }
});

router.get('/:nev', async (req, res) => {
    try {
        const nev = req.params.nev;
        const [rows] = await db.query('SELECT nev, email FROM Ugyfel WHERE nev = ?', [nev]);
        if (rows.length === 0) return res.status(404).json({ error: 'Ügyfél nem található' });
        res.json(rows[0]);
    } catch (err) {
        res.status(500).json({ error: err.message });
    }
});

export default router;