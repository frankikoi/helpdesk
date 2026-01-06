// Loader.jsx
function Loader({ message = "Loading..." }) {
    return (
        <div className="flex flex-col items-center justify-center min-h-[300px] p-6">
            <div className="w-12 h-12 border-4 border-red-600 border-t-transparent rounded-full animate-spin"></div>
            <p className="mt-4 text-gray-600">{message}</p>
        </div>
    );
}

export default Loader;
