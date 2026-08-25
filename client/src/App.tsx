import { APITester } from "./APITester";
import "./index.css";

import logo from "./logo.svg";
import reactLogo from "./react.svg";
import {useState} from "react";

export function App() {
    
    
    const [data, setdata] = useState()
    
  return (
    <div className="app">
      <button onClick={() => {
          fetch('http://localhost:5241/GetCasinos').then(r => r.json().then(json => {
              
              setdata(json)
              console.log(json)}))

      }}>click me to get beautiful data from our casino API</button>
        {
            JSON.stringify(data)
        }
    </div>
  );
}

export default App;
