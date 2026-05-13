
import React from 'react';
import axios from 'axios';
import { useAuth } from 'react-oidc-context';
import { Download } from '@solar-icons/react';

interface DownloadSessionYearlyPdfProps {
    buttonText?: string;
    className?: string;
}

const DownloadSessionYearlyPdf: React.FC<DownloadSessionYearlyPdfProps> = ({ buttonText = 'Download Jaaroverzicht (PDF)', className }) => {
    const { user } = useAuth();

    const handleDownload = async () => {
        if (!user) return alert('Niet ingelogd');

        try {
            // Haal PDF op
            const { data } = await axios.get(
                `${import.meta.env.VITE_BASEURL_API}/sessionpdf/yearly`,
                {
                    headers: { Authorization: `Bearer ${user.access_token}` },
                    responseType: 'blob'
                }
            );

            // Download via tijdelijke link
            const url = window.URL.createObjectURL(data);
            const link = document.createElement('a');
            link.href = url;
            link.download = `jaaroverzicht_${new Date().getFullYear()}.pdf`;
            link.click();
            window.URL.revokeObjectURL(url);
        } catch {
            alert('Download mislukt');
        }
    };

    return (
        <button onClick={handleDownload} className={`${className} gap-3`}>
            <Download/>
            {buttonText}
        </button>
    );
};

export default DownloadSessionYearlyPdf;
