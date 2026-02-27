import express from "express";
import db from '../config/db.js';

const router = express.Router();

router.get('/', async (req, res) => {
    try {
        const [rows] = await db.query('SELECT id, nev, cim FROM Kolcsonzo');
        res.json(rows);
    } catch (err) {
        res.status(500).json({ error: err.message });
    }
});


router.get('/:id', async (req, res) => {
    try {
        const [rows] = await db.query('SELECT id, nev, cim FROM Kolcsonzo WHERE id = ?', [req.params.id]);
        if (rows.length === 0) return res.status(404).json({ error: 'Telephely nem található' });
        res.json(rows[0]);
    } catch (err) {
        res.status(500).json({ error: err.message });
    }
});

export default router;