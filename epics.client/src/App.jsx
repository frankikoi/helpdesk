import { Routes, Route, Navigate } from "react-router-dom";

import LoginPage from "./Presentation/Pages/LoginPage.jsx";
import LandingPage from "./Presentation/Pages/LandingPage.jsx";


function App() {

    return (
        <Routes>
            <Route
                index
                element={
                    <LoginPage/>
                }
            />

            <Route path="landing" element={<LandingPage />} />

            {/*<Route path="*" element={<NotFoundPage />} />*/}
        </Routes>
    );
}


export default App;
