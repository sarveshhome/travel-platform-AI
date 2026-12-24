import { httpClient } from '../../../shared/api/httpClient';

export const carApi = {
  search(params) {
    return httpClient.get('/cars/search', { params });
  }
};