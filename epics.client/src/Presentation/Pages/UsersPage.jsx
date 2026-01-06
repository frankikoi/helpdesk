import { useState } from "react";
import { Users, UserPlus, Trash2, Edit } from "lucide-react";

function UsersPage() {
    const [users, setUsers] = useState([
        { id: 1, name: "John Doe", role: "Administrator" },
        { id: 2, name: "Jane Smith", role: "User" },
        { id: 3, name: "Alice Johnson", role: "Moderator" },
    ]);

    return (
        <div className="flex p-6 bg-gray-100">
            {/* Card Container */}
            <div className="w-full bg-white rounded-xl shadow-lg p-6 flex flex-col space-y-6">
                {/* Header */}
                <div className="flex items-center justify-between">
                    <div className="flex items-center space-x-2">
                        <Users className="w-8 h-8 text-red-600" />
                        <h1 className="text-3xl font-bold text-gray-800">Users</h1>
                    </div>
                    <button className="flex items-center space-x-2 bg-red-600 text-white px-4 py-2 rounded shadow hover:bg-red-700 transition">
                        <UserPlus className="w-5 h-5" />
                        <span>Add User</span>
                    </button>
                </div>

                {/* Search bar */}
                <div>
                    <input
                        type="text"
                        placeholder="Search users..."
                        className="w-full md:w-1/3 p-2 border border-gray-300 rounded shadow-sm focus:outline-none focus:ring-2 focus:ring-red-600"
                    />
                </div>

                {/* Users table */}
                <div className="overflow-x-auto">
                    <table className="min-w-full bg-white rounded-lg">
                        <thead className="bg-red-50 rounded-t-lg">
                            <tr>
                                <th className="text-left p-3">ID</th>
                                <th className="text-left p-3">Name</th>
                                <th className="text-left p-3">Role</th>
                                <th className="text-left p-3">Actions</th>
                            </tr>
                        </thead>
                        <tbody>
                            {users.map((user) => (
                                <tr key={user.id} className="border-b hover:bg-red-50">
                                    <td className="p-3">{user.id}</td>
                                    <td className="p-3">{user.name}</td>
                                    <td className="p-3">{user.role}</td>
                                    <td className="p-3 flex space-x-2">
                                        <button className="p-2 bg-yellow-100 rounded hover:bg-yellow-200 transition">
                                            <Edit className="w-4 h-4 text-yellow-600" />
                                        </button>
                                        <button className="p-2 bg-red-100 rounded hover:bg-red-200 transition">
                                            <Trash2 className="w-4 h-4 text-red-600" />
                                        </button>
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                </div>

                {/* Footer */}
                <div className="text-gray-400 text-sm text-center mt-4">
                    &copy; {new Date().getFullYear()} e-Pics
                </div>
            </div>
        </div>
    );
}

export default UsersPage;
