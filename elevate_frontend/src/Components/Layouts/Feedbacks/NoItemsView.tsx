const NoItemsView = ({ message }: { message: string }) => {
    return (
        <div className="text-gray-300">
            {message}
        </div>
    );
};

export default NoItemsView;
