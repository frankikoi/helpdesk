// LayoutPage.jsx
import { useState } from "react";
import { Home, Building , User, Users, Settings, LogOut, Bell, Menu, X, Dice1, Dice2, Dice3, Dice4, Dice5, Dice6, Clipboard } from "lucide-react";
import { useNavigate, Navigate } from "react-router-dom";

const LayoutPage = ({ children }) => {
    const [activeMenu, setActiveMenu] = useState("Dashboard");
    const [sidebarOpen, setSidebarOpen] = useState(true);
    const diceIcons = [Dice1, Dice2, Dice3, Dice4, Dice5, Dice6];
    const [dice, setDice] = useState(0);

    const rollDice = () => {
        const random = Math.floor(Math.random() * diceIcons.length);
        setDice(random);
    };
    const navigate = useNavigate();
    const toggleSidebar = () => setSidebarOpen(!sidebarOpen);

    const MenuItem = ({ icon: Icon, label }) => (
        <li
            className={`flex items-center space-x-2 p-2 rounded cursor-pointer 
                  ${activeMenu === label ? "bg-red-100 font-semibold" : "hover:bg-red-50"}`}
            onClick={() => setActiveMenu(label)}
        >
            <Icon className="w-5 h-5 text-red-600" />
            <span>{label}</span>
        </li>
    );

    const CurrentDice = diceIcons[dice];

    return (
        <div className="min-h-screen bg-gray-100 flex flex-col">
            {/* Header */}
            <header className="sticky top-0 z-50 bg-red-600 text-white p-4 flex justify-between items-center shadow-md">
                {/* Left side: Toggle + Logo */}
                <div className="flex items-center space-x-4">
                    {/* Sidebar toggle button */}
                    <button
                        onClick={toggleSidebar}
                        className="text-white p-2 rounded hover:bg-red-700 focus:outline-none focus:ring-2 focus:ring-white"
                    >
                        {sidebarOpen ? <X className="w-6 h-6" /> : <Menu className="w-6 h-6" />}
                    </button>

              
                </div>

                {/* Right side: Actions */}
                <div className="flex items-center space-x-4">
                    <button
                        onClick={rollDice}
                        className="flex items-center space-x-1 bg-white text-red-600 px-3 py-1 rounded shadow hover:bg-gray-100 transition"
                    >
                        <CurrentDice className="w-5 h-5 animate-bounce" />
                        <span>Roll Dice</span>
                    </button>
                    <img src="/Mufg Logo.png" alt="Logo" className="mx-auto w-32" />

                </div>
            </header>


            <div className="flex flex-1">
                {/* Sidebar */}
                {sidebarOpen && (
                    <aside className="w-64 bg-white shadow-md flex flex-col justify-between sticky top-0 h-screen">
                        {/* Sidebar Title */}
                        <div className="flex items-center text-2xl font-bold text-red-600 p-4 border-b space-x-2">
                            <Clipboard className="w-6 h-6" />
                            <span>e-Pics</span>
                        </div>

                        {/* Menu Items */}
                        {/* Sidebar Menu Items */}
                        <ul className="flex-1 p-4 space-y-2">
                            <li
                                className={`flex items-center space-x-2 p-2 rounded cursor-pointer 
                                ${activeMenu === "Users" ? "bg-red-100 font-semibold" : "hover:bg-red-50"}`}
                                onClick={() => {
                                    setActiveMenu("Users");
                                    navigate("/users"); // navigate to Users page
                                }}
                            >
                                <Users className="w-5 h-5 text-red-600" />
                                <span>Users</span>
                            </li>
                            <li
                                className={`flex items-center space-x-2 p-2 rounded cursor-pointer 
                                ${activeMenu === "Department" ? "bg-red-100 font-semibold" : "hover:bg-red-50"}`}
                                onClick={() => {
                                    setActiveMenu("Department");
                                    navigate("/department"); // navigate to Department page
                                }}
                            >
                                <Building className="w-5 h-5 text-red-600" />
                                <span>Department</span>
                            </li>

                            <li
                                className={`flex items-center space-x-2 p-2 rounded cursor-pointer 
                                ${activeMenu === "Profile" ? "bg-red-100 font-semibold" : "hover:bg-red-50"}`}
                                onClick={() => {
                                    setActiveMenu("Profile");
                                    navigate("/profile"); // navigate to Profile page
                                }}
                            >
                                <User className="w-5 h-5 text-red-600" />
                                <span>Profile</span>
                            </li>

                            <li
                                className={`flex items-center space-x-2 p-2 rounded cursor-pointer 
                                ${activeMenu === "Settings" ? "bg-red-100 font-semibold" : "hover:bg-red-50"}`}
                                onClick={() => {
                                    setActiveMenu("Settings");
                                    navigate("/settings"); // navigate to Settings page
                                }}
                            >
                                <Settings className="w-5 h-5 text-red-600" />
                                <span>Settings</span>
                            </li>
                        </ul>


                        {/* Footer */}
                        <button className="flex items-center justify-center space-x-2 w-full bg-red-600 hover:bg-red-700 text-white py-2 rounded shadow transition">
                            <LogOut className="w-5 h-5" />
                            <span>Logout</span>
                        </button>
                        <div className="flex flex-col p-4 border-t text-center space-y-2">
                            <div className="text-gray-400 text-sm">&copy; {new Date().getFullYear()} e-Pics</div>
                        </div>
                    </aside>
                )}


                {/* Main Content */}
                <main className="flex-1 p-6 bg-gray-100">{children}</main>
            </div>

        </div>
    );
};

export default LayoutPage;
