import React from "react";

function ModuleCard({ icon: Icon, title, onAdd, children }) {
    return (
        <div className="bg-white rounded-xl shadow-lg p-6 flex flex-col space-y-6 w-full">
            {/* Header */}
            <div className="flex items-center justify-between">
                <div className="flex items-center space-x-2">
                    <Icon className="w-8 h-8 text-red-600" />
                    <h1 className="text-3xl font-bold text-gray-800">{title}</h1>
                </div>
                <button
                    onClick={onAdd}
                    className="flex items-center space-x-2 bg-red-600 text-white px-4 py-2 rounded shadow hover:bg-red-700 transition"
                >
                    <span>Add {title}</span>
                </button>
            </div>

            {/* Search bar */}
            <div>
                <input
                    type="text"
                    placeholder={`Search ${title.toLowerCase()}...`}
                    className="w-full md:w-1/3 p-2 border border-gray-300 rounded shadow-sm focus:outline-none focus:ring-2 focus:ring-red-600"
                />
            </div>

            {/* Content (table, list, etc.) */}
            <div className="overflow-x-auto">{children}</div>

            {/* Footer */}
            <div className="text-gray-400 text-sm text-center mt-4">
                &copy; {new Date().getFullYear()} e-Pics
            </div>
        </div>
    );
}

export default ModuleCard;
