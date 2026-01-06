const LoadingView = ({ message = "Loading..." }: { message?: string }) => {
    return (
        <div className="text-white flex items-center gap-2">
            <div className="animate-spin rounded-full h-5 w-5 border-b-2 border-white"></div>
            {message}
        </div>
    );
};

export default LoadingView;
