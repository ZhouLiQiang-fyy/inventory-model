import request from '@/utils/request'

// 查询库存模型
export function getInventoryModelList(query) {
	return request({
		url: '/inventory/GetInventoryModelHaveBomList',
		method: 'get',
		params: query
	})
}

// 导出库存模型
export function exportToExcelHaveBom(query) {
	return request({
		url: '/inventory/ExportToExcelHaveBom?orderDtoStr=' + query,
		method: 'get'
	})
}