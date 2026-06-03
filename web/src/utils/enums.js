// 枚举与显示文案（与后端 SmartFactoryIoT.Core.Enums 对应）

export const deviceStatusOptions = [
  { value: 0, label: '离线' },
  { value: 1, label: '在线' },
  { value: 2, label: '故障' }
]

export const deviceTypeOptions = [
  { value: 1, label: '读卡器' },
  { value: 2, label: '录像机' },
  { value: 3, label: '摄像头' },
  { value: 4, label: '电视' },
  { value: 5, label: '引导灯' },
  { value: 6, label: '三色灯' }
]

export const vehicleTypeOptions = [
  { value: 1, label: '托盘' },
  { value: 2, label: '料箱' },
  { value: 3, label: '周转车' }
]

export const labelTypeOptions = [
  { value: 1, label: '超高频' },
  { value: 2, label: '高频' },
  { value: 3, label: '低频' }
]

export const postingTypeOptions = [
  { value: 1, label: '入库' },
  { value: 2, label: '出库' },
  { value: 3, label: '移库' }
]

export const faultStateOptions = [
  { value: 0, label: '未处理' },
  { value: 1, label: '已处理' }
]

export const enableOptions = [
  { value: true, label: '启用' },
  { value: false, label: '禁用' }
]

export function labelOf(options, value) {
  const hit = options.find((o) => o.value === value)
  return hit ? hit.label : value
}
