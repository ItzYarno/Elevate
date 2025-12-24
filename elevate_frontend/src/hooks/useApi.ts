import { useAuth } from 'react-oidc-context';
import axios, { AxiosRequestConfig, AxiosResponse } from 'axios';

const API_BASE_URL = 'http://localhost:5044';

/**
 * Custom hook voor API calls met automatische authenticatie
 * Voegt automatisch de Bearer token toe aan elke request
 */
export function useApi() {
    const { user, isAuthenticated } = useAuth();

    /**
     * Maak een authenticated API call
     * @param endpoint - API endpoint (zonder base URL)
     * @param config - Axios configuratie opties
     * @returns Axios response
     */
    const apiCall = async <T = any>(
        endpoint: string,
        config: AxiosRequestConfig = {}
    ): Promise<AxiosResponse<T>> => {
        if (!isAuthenticated || !user) {
            throw new Error('Not authenticated');
        }

        const response = await axios({
            url: `${API_BASE_URL}${endpoint}`,
            ...config,
            headers: {
                'Authorization': `Bearer ${user.access_token}`,
                'Content-Type': 'application/json',
                ...config.headers,
            },
        });

        return response;
    };

    /**
     * GET request
     */
    const get = async <T = any>(endpoint: string, config?: AxiosRequestConfig) => {
        return apiCall<T>(endpoint, { ...config, method: 'GET' });
    };

    /**
     * POST request
     */
    const post = async <T = any>(endpoint: string, data?: any, config?: AxiosRequestConfig) => {
        return apiCall<T>(endpoint, { ...config, method: 'POST', data });
    };

    /**
     * PUT request
     */
    const put = async <T = any>(endpoint: string, data?: any, config?: AxiosRequestConfig) => {
        return apiCall<T>(endpoint, { ...config, method: 'PUT', data });
    };

    /**
     * DELETE request
     */
    const del = async <T = any>(endpoint: string, config?: AxiosRequestConfig) => {
        return apiCall<T>(endpoint, { ...config, method: 'DELETE' });
    };

    return {
        apiCall,
        get,
        post,
        put,
        delete: del,
        userId: user?.profile.sub,
        userName: user?.profile.name || user?.profile.email,
        isAuthenticated,
    };
}
