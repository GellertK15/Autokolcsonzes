import express from 'express';
import db from '../config/db.js';
const router = express.Router();

router.get('/', async (req, res) => {
    try {
        const [rows] = await db.query('SELECT rendszam, automarka, automodell, napi_dij FROM Auto');
        res.json(rows);
    } catch (err) {
        res.status(500).json({ error: err.message });
    }
});

router.get('/:rendszam', async (req, res) => {
    try {
        const rendszam = req.params.rendszam;
        const [rows] = await db.query('SELECT rendszam, automarka, automodell, napi_dij FROM Auto WHERE rendszam = ?', [rendszam]);
        if (rows.length === 0) return res.status(404).json({ error: 'Auto nem található' });
        res.json(rows[0]);
    } catch (err) {
        res.status(500).json({ error: err.message });
    }
});

export default router;