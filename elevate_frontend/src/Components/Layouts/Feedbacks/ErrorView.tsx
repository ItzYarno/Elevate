const ErrorView = ({ message }: { message: string }) => {
    return (
        <div className="bg-red-500/20 border border-red-500 text-red-200 p-4 rounded-lg">
            <strong>Error:</strong> {message}
        </div>
    );
};

export default ErrorView;
