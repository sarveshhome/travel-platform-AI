import { httpClient } from '../../../shared/api/httpClient';

export const flightApi = {
  search(params) {
    return httpClient.get('/flights/search', { params });
  }
};