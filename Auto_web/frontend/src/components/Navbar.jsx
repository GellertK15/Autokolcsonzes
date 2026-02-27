import React from "react";
import { Link } from "react-router-dom";

const Navbar = () => (
  <nav>
    <Link to="/autok">Autók</Link> |{" "}
    <Link to="/kolcsonzesek">Kölcsönzések</Link> |{" "}
    <Link to="/ujkolcsonzes">Új kölcsönzés</Link>
  </nav>
);

export default Navbar;