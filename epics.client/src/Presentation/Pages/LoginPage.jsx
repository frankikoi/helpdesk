import React, { useState, useEffect } from "react";
import { toast } from "react-hot-toast";
import { useNavigate, Navigate } from "react-router-dom";
import Swal from "sweetalert2";

import { LogIn, User, Lock, Loader2, Dice1, Dice2, Dice3, Dice4, Dice5, Dice6 } from "lucide-react";
import withReactContent from "sweetalert2-react-content";
import * as  loginApi from "@/Infastructure/Api/loginApi";
import { hasValidSession, clearSession } from "@/utils/authStorage";

const Login = () => {
    const [loginData, setLoginData] = useState({
        email: "",
        password: ""
    });
    const [redirect, setRedirect] = useState(false);
    const [loading, setLoading] = useState(false); // NEW state
    const [errorMessage, setErrorMessage] = useState("");
    const MySwal = withReactContent(Swal);
    const navigate = useNavigate();

    const handleChange = (e) => {
        const { name, value } = e.target;
        setLoginData((prev) => ({ ...prev, [name]: value }));
    };

 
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
            <div className="flex justify-center items-center mt-4">
                <CurrentDice className="w-20 h-20 text-red-600 animate-bounce" />
            </div>
        );
    };


    const handleLogin = async (e) => {
        e.preventDefault();
        setLoading(true);
        setErrorMessage("");

        try {
            const response = await loginApi.login(loginData);

            const token = response.item.token;
            const refreshToken = response.item.refreshToken;

            localStorage.setItem("jwt", token);
            localStorage.setItem("refreshToken", refreshToken);
            navigate("/landing");
        } catch (err) {
            clearSession();
            const message =
                err.response?.data?.message || "Login failed. Please check your credentials.";
            setErrorMessage(message);
            toast.error(message);
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        if (hasValidSession()) {
            navigate("/landing", { replace: true });
        }
    }, [navigate]);



    if (redirect) {
        return <Navigate to="/" />;
    }

    return (
        <div className="flex flex-col items-center justify-center min-h-screen bg-gray-100 p-4 font-sans">
            <div className="text-center mb-8">
                <img src="/Mufg Logo.png" alt="Logo" className="mx-auto w-72" />
                <span className="block mt-2 text-2xl font-semibold text-gray-800">
                    EPICS
                </span>
            </div>

            <div className="bg-white shadow-xl rounded-xl w-full max-w-md">
                <div className="p-8">
                    <header className="text-center mb-6">
                        <div className="flex justify-center items-center space-x-1">
                            <LogIn className="text-gray-500 w-8 h-8" />
                            <h1 className="text-2xl font-bold text-gray-800">Sign In</h1>
                        </div>
                    </header>

                    <form onSubmit={handleLogin}>
                        <div className="mb-4">
                            <label className="block text-gray-700 text-sm font-medium mb-2" htmlFor="email">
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
                                    value={loginData.email}
                                    onChange={handleChange}
                                    required
                                />
                            </div>
                        </div>

                        <div className="mb-6">
                            <label className="block text-gray-700 text-sm font-medium mb-2" htmlFor="password">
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
                                    value={loginData.password}
                                    onChange={handleChange}
                                    required
                                />
                            </div>
                        </div>

                        <button
                            type="submit"
                            disabled={loading}
                            className="w-full bg-red-600 hover:bg-red-700 text-white font-semibold py-2 rounded shadow 
               focus:outline-none focus:ring-2 focus:ring-red-400 focus:ring-offset-2 
               disabled:opacity-70 flex items-center justify-center 
               transition-all duration-300 ease-in-out"
                        >
                            {loading ? (
                                <span className="flex items-center space-x-2 animate-fade-in">
                                    <Loader2 className="animate-spin h-5 w-5" />
                                    <span className="tracking-wide">Signing in...</span>
                                </span>
                            ) : (
                                <span className="animate-fade-in">Sign In</span>
                            )}
                        </button>
                        {errorMessage && (
                            <p className="mt-4 text-red-600 text-sm text-center">{errorMessage}</p>
                        )}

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
