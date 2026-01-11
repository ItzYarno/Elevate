interface InlogProps {
    onClick: () => void;

}

import { useToast } from '../Hooks/useToast';

const Inlog = ({ onClick} : InlogProps ) => {
    const toast = useToast();
    const handleLogin = () => {
        toast.info('Je wordt ingelogd...');
        onClick();
    };
    return (
        <div className="relative h-screen w-screen overflow-hidden">

            <div className="absolute inset-0 bg-[url('/Inlogging_Background.png')] bg-cover bg-center" />
            <div className="relative z-10 flex items-center justify-center h-full">
                <div className="bg-white rounded-lg shadow-2xl p-8 max-w-md w-full mx-4">
                    <div className="text-center">
                        <h1 className="text-4xl font-bold text-gray-800 mb-2">
                            Elevate
                        </h1>
                        <p className="text-gray-600 mb-8">
                            Track your climbing progress
                        </p>

                        <button
                            className="w-full px-6 py-3 bg-low-green hover:bg-high-green text-background font-bold rounded-lg transition-colors cursor-pointer"
                            onClick={handleLogin}>
                            Sign In to Continue
                        </button>

                        <p className="text-sm text-gray-500 mt-6">
                            Please authenticate to access your climbing projects
                        </p>
                    </div>
                </div>
            </div>

        </div>
    );
};

export default Inlog;
