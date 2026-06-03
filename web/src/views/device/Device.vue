<template>
  <div class="page-container">
    <el-form :inline="true" :model="query" class="search-bar">
      <el-form-item label="基地">
        <el-select v-model="query.baseCode" clearable filterable placeholder="全部基地" style="width: 160px">
          <el-option v-for="b in baseList" :key="b.code" :label="b.name" :value="b.code" />
        </el-select>
      </el-form-item>
      <el-form-item label="设备类型">
        <el-select v-model="query.type" clearable placeholder="全部" style="width: 130px">
          <el-option v-for="o in deviceTypeOptions" :key="o.value" :label="o.label" :value="o.value" />
        </el-select>
      </el-form-item>
      <el-form-item label="设备状态">
        <el-select v-model="query.status" clearable placeholder="全部" style="width: 120px">
          <el-option v-for="o in deviceStatusOptions" :key="o.value" :label="o.label" :value="o.value" />
        </el-select>
      </el-form-item>
      <el-form-item>
        <el-button type="primary" @click="search">查询</el-button>
        <el-button @click="reset">重置</el-button>
      </el-form-item>
    </el-form>

    <div class="table-toolbar"><el-button type="primary" @click="openForm()">新增</el-button></div>

    <el-table :data="list" v-loading="loading" border stripe>
      <el-table-column type="index" label="#" width="50" />
      <el-table-column prop="deviceCode" label="设备编码" />
      <el-table-column prop="deviceName" label="设备名称" />
      <el-table-column label="设备类型" width="100">
        <template #default="{ row }">{{ labelOf(deviceTypeOptions, row.type) }}</template>
      </el-table-column>
      <el-table-column prop="mac" label="MAC地址" />
      <el-table-column prop="ip" label="设备IP" />
      <el-table-column label="设备状态" width="90">
        <template #default="{ row }"><el-tag :type="statusTag(row.status)">{{ labelOf(deviceStatusOptions, row.status) }}</el-tag></template>
      </el-table-column>
      <el-table-column label="是否启用" width="80">
        <template #default="{ row }"><el-tag :type="row.isEnable ? 'success' : 'info'">{{ row.isEnable ? '启用' : '禁用' }}</el-tag></template>
      </el-table-column>
      <el-table-column prop="baseName" label="基地" />
      <el-table-column prop="factoryName" label="工厂" />
      <el-table-column prop="plantName" label="厂房" />
      <el-table-column prop="doorWayName" label="门洞" />
      <el-table-column label="操作" width="220" fixed="right">
        <template #default="{ row }">
          <el-button link type="primary" @click="openForm(row)">编辑</el-button>
          <el-button link :type="row.isEnable ? 'warning' : 'success'" @click="handleEnable(row, !row.isEnable)">{{ row.isEnable ? '禁用' : '启用' }}</el-button>
          <el-button link type="danger" @click="handleDelete(row)">删除</el-button>
        </template>
      </el-table-column>
    </el-table>

    <div class="pagination-bar">
      <el-pagination background layout="total, sizes, prev, pager, next" :total="total"
        :current-page="pageNo" :page-size="pageSize" :page-sizes="[10, 20, 50, 100]"
        @current-change="onPageChange" @size-change="onSizeChange" />
    </div>

    <el-dialog v-model="dialogVisible" :title="form.id ? '编辑设备' : '新增设备'" width="520px">
      <el-form ref="formRef" :model="form" :rules="rules" label-width="90px">
        <el-form-item label="设备编码" prop="deviceCode"><el-input v-model="form.deviceCode" /></el-form-item>
        <el-form-item label="设备名称"><el-input v-model="form.deviceName" /></el-form-item>
        <el-form-item label="设备类型" prop="type">
          <el-select v-model="form.type" placeholder="请选择设备类型" style="width: 100%">
            <el-option v-for="o in deviceTypeOptions" :key="o.value" :label="o.label" :value="o.value" />
          </el-select>
        </el-form-item>
        <el-form-item label="MAC地址"><el-input v-model="form.mac" /></el-form-item>
        <el-form-item label="设备IP"><el-input v-model="form.ip" /></el-form-item>
        <el-form-item label="基地">
          <el-select v-model="form.baseCode" filterable placeholder="请选择基地" style="width: 100%" @change="onBaseChange">
            <el-option v-for="b in baseList" :key="b.code" :label="b.name" :value="b.code" />
          </el-select>
        </el-form-item>
        <el-form-item label="工厂">
          <el-select v-model="form.factoryCode" filterable clearable placeholder="请选择工厂" style="width: 100%">
            <el-option v-for="f in factoryList" :key="f.code" :label="f.name" :value="f.code" />
          </el-select>
        </el-form-item>
        <el-form-item label="厂房">
          <el-select v-model="form.plantCode" filterable placeholder="请选择厂房" style="width: 100%" @change="onPlantChange">
            <el-option v-for="p in plantList" :key="p.code" :label="p.name" :value="p.code" />
          </el-select>
        </el-form-item>
        <el-form-item label="门洞">
          <el-select v-model="form.doorWayCode" filterable clearable placeholder="请选择门洞" style="width: 100%">
            <el-option v-for="d in doorWayList" :key="d.code" :label="d.name" :value="d.code" />
          </el-select>
        </el-form-item>
        <el-form-item label="资产编号"><el-input v-model="form.assetNumber" /></el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" @click="submitForm">保存</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { deviceApi, homeBaseApi, plantApi, doorWayApi, factoryApi } from '@/api/modules'
import { useCrud } from '@/composables/useCrud'
import { deviceStatusOptions, deviceTypeOptions, labelOf } from '@/utils/enums'

const { loading, list, total, pageNo, pageSize, query, load, search, reset, onPageChange, onSizeChange, handleDelete, handleEnable } =
  useCrud(deviceApi, { baseCode: '', type: null, status: null })

const baseList = ref([])
const factoryList = ref([])
const plantList = ref([])
const doorWayList = ref([])
const dialogVisible = ref(false)
const formRef = ref()
const form = ref({})
const rules = {
  deviceCode: [{ required: true, message: '请输入设备编码', trigger: 'blur' }],
  type: [{ required: true, message: '请选择设备类型', trigger: 'change' }]
}

function statusTag(s) { return s === 1 ? 'success' : s === 2 ? 'danger' : 'info' }

async function onBaseChange() {
  plantList.value = await plantApi.codes(form.value.baseCode)
}
async function onPlantChange() {
  form.value.doorWayCode = ''
  doorWayList.value = await doorWayApi.codes(form.value.plantCode)
}

function openForm(row) {
  form.value = row
    ? { ...row }
    : { deviceCode: '', deviceName: '', type: null, mac: '', ip: '', baseCode: '', factoryCode: '', plantCode: '', doorWayCode: '', assetNumber: '' }
  dialogVisible.value = true
  if (form.value.plantCode) doorWayApi.codes(form.value.plantCode).then((d) => (doorWayList.value = d))
}

async function submitForm() {
  await formRef.value.validate()
  if (form.value.id) await deviceApi.update(form.value)
  else await deviceApi.create(form.value)
  ElMessage.success('保存成功')
  dialogVisible.value = false
  load()
}

onMounted(async () => {
  load()
  baseList.value = await homeBaseApi.codes()
  factoryList.value = await factoryApi.codes()
  plantList.value = await plantApi.codes()
})
</script>
