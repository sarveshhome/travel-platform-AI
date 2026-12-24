import { httpClient } from '../../../shared/api/httpClient';

export const hotelApi = {
  search(params) {
    return httpClient.get('/hotels/search', { params });
  }
};