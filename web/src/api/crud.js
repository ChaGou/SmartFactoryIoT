import request from '@/utils/request'

// 通用 CRUD API 工厂：对应后端 5 个标准接口 page/create/update/delete/enable
export function createCrudApi(prefix) {
  return {
    page: (data) => request.post(`${prefix}page`, data),
    create: (data) => request.post(`${prefix}create`, data),
    update: (data) => request.post(`${prefix}update`, data),
    remove: (ids) => request.post(`${prefix}delete`, ids),
    enable: (ids, IsEnable) =>
      request.post(`${prefix}enable?IsEnable=${IsEnable}`, ids)
  }
}

export { request }
