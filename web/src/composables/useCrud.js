import { ref, reactive } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'

/**
 * 列表页通用逻辑：分页查询 / 删除 / 启用禁用
 * @param {object} api  含 page / remove / enable 的 API 对象
 * @param {object} initialQuery 查询条件初始值
 */
export function useCrud(api, initialQuery = {}) {
  const loading = ref(false)
  const list = ref([])
  const total = ref(0)
  const pageNo = ref(1)
  const pageSize = ref(20)
  const defaults = JSON.parse(JSON.stringify(initialQuery))
  const query = reactive({ ...initialQuery })

  async function load() {
    loading.value = true
    try {
      const res = await api.page({ ...query, pageNo: pageNo.value, pageSize: pageSize.value })
      list.value = res?.items || []
      total.value = res?.totalCount || 0
    } finally {
      loading.value = false
    }
  }

  function search() {
    pageNo.value = 1
    load()
  }

  function reset() {
    Object.assign(query, JSON.parse(JSON.stringify(defaults)))
    pageNo.value = 1
    load()
  }

  function onPageChange(p) {
    pageNo.value = p
    load()
  }

  function onSizeChange(s) {
    pageSize.value = s
    pageNo.value = 1
    load()
  }

  async function handleDelete(row) {
    await ElMessageBox.confirm('确认删除选中数据？', '提示', { type: 'warning' })
    await api.remove([row.id])
    ElMessage.success('删除成功')
    load()
  }

  async function handleEnable(row, isEnable) {
    await api.enable([row.id], isEnable)
    ElMessage.success(isEnable ? '已启用' : '已禁用')
    load()
  }

  return {
    loading, list, total, pageNo, pageSize, query,
    load, search, reset, onPageChange, onSizeChange, handleDelete, handleEnable
  }
}
