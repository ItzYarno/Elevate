import React from 'react';

interface DeleteConfirmModalProps {
  isOpen: boolean;
  onClose: () => void;
  onConfirm: () => void;
  loading?: boolean;
  title?: string;
}

const DeleteConfirmModal: React.FC<DeleteConfirmModalProps> = ({ isOpen, onClose, onConfirm, loading, title }) => {
  if (!isOpen) return null;
  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black bg-opacity-50">
      <div className="bg-secondary-background rounded-lg p-6 min-w-[300px]">
        <h2 className="text-lg font-bold mb-4 text-white">{title || 'Bevestig verwijderen'}</h2>
        <div className="mb-6 text-white">Weet je zeker dat je dit wilt verwijderen?</div>
        <div className="flex gap-2 justify-end">
          <button
            className="bg-red-600 text-white px-4 py-2 rounded hover:bg-red-700"
            onClick={onConfirm}
            disabled={loading}
          >
            Verwijderen
          </button>
          <button
            className="bg-gray-400 text-white px-4 py-2 rounded"
            onClick={onClose}
            disabled={loading}
          >
            Annuleren
          </button>
        </div>
      </div>
    </div>
  );
};

export default DeleteConfirmModal;
