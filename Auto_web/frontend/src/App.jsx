import { BrowserRouter as Router, Routes, Route } from "react-router-dom";
import Header from "./components/Header.jsx";
import Footer from "./components/Footer.jsx";
import Navbar from "./components/Navbar.jsx";
import Autok from "./pages/Autok.jsx";
import HomePage from "./pages/HomePage.jsx";
import Kolcsonzesek from "./pages/Kolcsonzesek.jsx";
import UjKolcsonzes from "./pages/UjKolcsonzes.jsx";

function App() {
  return (
    <Router>
      <Header />
      <Navbar /> 
      <main>
        <Routes>
          <Route path="/" element={<HomePage />} />
          <Route path="/autok" element={<Autok />} />
          <Route path="/kolcsonzesek" element={<Kolcsonzesek />} />
          <Route path="/ujkolcsonzes" element={<UjKolcsonzes />} />
          <Route path="*" element={<p>Oldal nem található</p>} />
        </Routes>
      </main>
      <Footer />
    </Router>
  )
}

export default App