// src/Presentation/Component/NoData.jsx
import { Inbox } from "lucide-react";

function NoData({ message = "No data found" }) {
    return (
        <div className="flex flex-col items-center justify-center min-h-[300px] p-6 text-gray-500">
            <Inbox className="w-16 h-16 text-red-400 mb-4" />
            <p className="text-lg font-medium">{message}</p>
            <p className="text-sm text-gray-400">Try adding new records to see them here.</p>
        </div>
    );
}

export default NoData;
