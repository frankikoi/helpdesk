import React, { useState, useEffect } from "react";
import axios from "axios";
import { useNavigate, Navigate } from "react-router-dom";
import Swal from "sweetalert2";

import mufgLogo from "../../../public/Mufg Logo.png";
import { LogIn, User, Lock, Dice1, Dice2, Dice3, Dice4, Dice5, Dice6 } from "lucide-react";
import withReactContent from "sweetalert2-react-content";

const Login = () => {
    const [formData, setFormData] = useState({
        email: "",
        password: ""
    });
    const [redirect, setRedirect] = useState(false);
    const MySwal = withReactContent(Swal);
    const navigate = useNavigate()

    const DiceRoller = () => {
        const diceIcons = [Dice1, Dice2, Dice3, Dice4, Dice5, Dice6];
        const [current, setCurrent] = useState(0);

        useEffect(() => {
            const interval = setInterval(() => {
                // pick a random face each tick
                const randomFace = Math.floor(Math.random() * diceIcons.length);
                setCurrent(randomFace);
            }, 200); // change every 200ms

            return () => clearInterval(interval);
        }, []);

        const CurrentDice = diceIcons[current];

        return (
            <div className="flex justify-center items-center mt-4">
                <CurrentDice className="w-20 h-20 text-red-600 animate-bounce" />
            </div>
        );
    };

    const handleChange = (e) => {
        const { name, value } = e.target;
        setFormData((prev) => ({
            ...prev,
            [name]: value
        }));
    };

    //const handleSubmit = (e) => {
    //    e.preventDefault();

    //    MySwal.fire({
    //        title: "Page is still in creation...",
    //        allowOutsideClick: false,
    //        html: <DiceRoller />,
    //        didOpen: () => {
    //            Swal.showLoading();
    //        }
    //    });
    //};

    if (redirect) {
        return <Navigate to="/" />;
    }

    return (
        <div className="flex flex-col items-center justify-center min-h-screen bg-gray-100 p-4 font-sans">
            {/* Logo + system title */}
            <div className="text-center mb-8">
                <img src={mufgLogo} alt="Logo" className="mx-auto w-72" />
                <span className="block mt-2 text-2xl font-semibold text-gray-800">
                    EPICS
                </span>
            </div>

            {/* Login Card */}
            <div className="bg-white shadow-xl rounded-xl w-full max-w-md">
                <div className="p-8">
                    <header className="text-center mb-6">
                        <div className="flex justify-center items-center space-x-1">
                            <LogIn className="text-gray-500 w-8 h-8" />
                            <h1 className="text-2xl font-bold text-gray-800">Sign In</h1>
                        </div>
                    </header>

                    <form>
                        <div className="mb-4">
                            <label
                                className="block text-gray-700 text-sm font-medium mb-2"
                                htmlFor="email"
                            >
                                Email
                            </label>
                            <div className="relative">
                                <User className="absolute left-3 top-2.5 text-gray-400 w-5 h-5" />
                                <input
                                    className="w-full border rounded pl-10 pr-3 py-2 text-gray-700 focus:outline-none focus:ring-2 focus:ring-blue-400"
                                    id="email"
                                    name="email"
                                    type="email"
                                    placeholder="you@example.com"
                                    value={formData.email}
                                    onChange={handleChange}
                                    required
                                />
                            </div>
                        </div>

                        <div className="mb-6">
                            <label
                                className="block text-gray-700 text-sm font-medium mb-2"
                                htmlFor="password"
                            >
                                Password
                            </label>
                            <div className="relative">
                                <Lock className="absolute left-3 top-2.5 text-gray-400 w-5 h-5" />
                                <input
                                    className="w-full border rounded pl-10 pr-3 py-2 text-gray-700 focus:outline-none focus:ring-2 focus:ring-blue-400"
                                    id="password"
                                    name="password"
                                    type="password"
                                    placeholder="********"
                                    value={formData.password}
                                    onChange={handleChange}
                                    required
                                />
                            </div>
                        </div>

                        {/*type="submit"*/}
                        <button
                            className="w-full bg-red-600 hover:bg-red-700 text-white font-semibold py-2 rounded shadow focus:outline-none focus:ring-2 focus:ring-red-400 focus:ring-offset-2 disabled:opacity-50"
                            onClick={() => navigate("/landing") }

                        >
                            Sign In
                        </button>
                    </form>

                    <footer className="mt-6 text-center">
                        <p className="text-gray-500 text-sm">
                            For assistance, contact HR Manila Branch
                        </p>
                    </footer>
                </div>
            </div>
        </div>
    );
};

export default Login;
