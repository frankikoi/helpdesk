import { useState, useEffect } from "react";
import {useNavigate } from "react-router-dom"
import { Dice1, Dice2, Dice3, Dice4, Dice5, Dice6 } from "lucide-react";



function LandingPage() {
    const navigate = useNavigate()

    const DiceRoller = () => {
        const diceIcons = [Dice1, Dice2, Dice3, Dice4, Dice5, Dice6];
        const [current, setCurrent] = useState(0);

        useEffect(() => {
            const interval = setInterval(() => {
                const randomFace = Math.floor(Math.random() * diceIcons.length);
                setCurrent(randomFace);
            }, 200);

            return () => clearInterval(interval);
        }, []);

        const CurrentDice = diceIcons[current];

        return (
            <div className="flex justify-center items-center mt-6">
                <CurrentDice className="w-24 h-24 text-green-500 animate-spin-slow drop-shadow-lg" />
            </div>
        );
    }

    return (
        <div className="flex flex-col items-center justify-center min-h-screen bg-gradient-to-br from-gray-900 via-gray-800 to-black text-white">
            <h1 className="text-3xl md:text-4xl font-extrabold tracking-wide mb-4">
                Page Under Construction
            </h1>
            <p className="text-gray-300 text-lg mb-6">
                We’re rolling the dice while building EPICS…
            </p>

            <DiceRoller />

            {/*<button*/}
            {/*    onClick={navigate(/login) }*/}
            {/*    className="mt-10 px-6 py-3 bg-green-600 hover:bg-green-700 text-white font-semibold rounded-lg shadow-md transition duration-300">*/}
            {/*    Back to Home*/}
            {/*</button>*/}
        </div>
    );
}

export default LandingPage;
