import React, { useEffect } from "react";
import { CloseCircle } from "@solar-icons/react";

type ModalSize = "sm" | "md" | "lg" | "xl" | "xxl" | "full";

interface ModalProps {
    isOpen: boolean;
    onClose: () => void;
    children: React.ReactNode;
    title?: string;
    description?: string;
    size?: ModalSize;
    showCloseButton?: boolean;
    closeOnBackdropClick?: boolean;
    closeOnEscape?: boolean;
    className?: string;
}

export default function Modal({
    isOpen,
    onClose,
    children,
    title,
    description,
    size = "md",
    showCloseButton = true,
    closeOnBackdropClick = true,
    closeOnEscape = true,
    className = "",
}: ModalProps) {
    // Size mapping
    const sizeClasses: Record<ModalSize, string> = {
        sm: "max-w-sm",
        md: "max-w-md",
        lg: "max-w-lg",
        xl: "max-w-xl",
        xxl: "max-w-3xl",
        full: "max-w-full m-4",
    };

    // Handle escape key
    useEffect(() => {
        if (!isOpen || !closeOnEscape) return;

        const handleEscape = (e: KeyboardEvent) => {
            if (e.key === "Escape") {
                onClose();
            }
        };

        document.addEventListener("keydown", handleEscape);
        return () => document.removeEventListener("keydown", handleEscape);
    }, [isOpen, closeOnEscape, onClose]);

    // Prevent body scroll when modal is open
    useEffect(() => {
        if (isOpen) {
            document.body.style.overflow = "hidden";
        } else {
            document.body.style.overflow = "unset";
        }

        return () => {
            document.body.style.overflow = "unset";
        };
    }, [isOpen]);

    // Don't render if not open
    if (!isOpen) return null;

    // Handle backdrop click
    const handleBackdropClick = (e: React.MouseEvent<HTMLDivElement>) => {
        if (closeOnBackdropClick && e.target === e.currentTarget) {
            onClose();
        }
    };

    return (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/60 backdrop-blur-md animate-in fade-in duration-200" onClick={handleBackdropClick}>
            <div className={`relative bg-secondary-background border border-tertiary-foreground rounded-lg shadow-xl w-full ${sizeClasses[size]} animate-in zoom-in-95 duration-200 max-h-[90vh] flex flex-col ${className}`}>
                {(title || showCloseButton) && (
                    <div className="flex justify-between p-5 flex-shrink-0">
                        <div className="space-y-0.5">
                            {title && (
                                <h2 className="text-2xl font-playfair font-bold text-white">
                                    {title}
                                </h2>
                            )}
                            {description && (
                                <p className="text-secondary-foreground font-inter font-sm">
                                    {description}
                                </p>
                            )}
                        </div>
                        {showCloseButton && (
                            <button onClick={onClose} className="ml-auto p-2 rounded-lg cursor-pointer text-secondary-foreground hover:text-white hover:bg-tertiary-background transition-colors">
                                <CloseCircle />
                            </button>
                        )}
                    </div>
                )}

                <div className="px-5 pb-5 overflow-y-auto">{children}</div>
            </div>
        </div>
    );
}
