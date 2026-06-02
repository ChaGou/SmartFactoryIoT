<template>
  <div class="page-container">
    <el-form :inline="true" :model="query" class="search-bar">
      <el-form-item label="载具类型">
        <el-select v-model="query.type" clearable placeholder="全部" style="width: 130px">
          <el-option v-for="o in vehicleTypeOptions" :key="o.value" :label="o.label" :value="o.value" />
        </el-select>
      </el-form-item>
      <el-form-item label="标签类型">
        <el-select v-model="query.labelType" clearable placeholder="全部" style="width: 130px">
          <el-option v-for="o in labelTypeOptions" :key="o.value" :label="o.label" :value="o.value" />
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
      <el-table-column prop="vehicleCode" label="设备编码" />
      <el-table-column prop="vehicleName" label="载具名称" />
      <el-table-column label="载具类型" width="100"><template #default="{ row }">{{ labelOf(vehicleTypeOptions, row.type) }}</template></el-table-column>
      <el-table-column label="标签类型" width="100"><template #default="{ row }">{{ labelOf(labelTypeOptions, row.labelType) }}</template></el-table-column>
      <el-table-column prop="baseCode" label="基地代码" />
      <el-table-column prop="factoryCode" label="工厂代码" />
      <el-table-column label="是否启用" width="80">
        <template #default="{ row }"><el-tag :type="row.isEnable ? 'success' : 'info'">{{ row.isEnable ? '启用' : '禁用' }}</el-tag></template>
      </el-table-column>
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

    <el-dialog v-model="dialogVisible" :title="form.id ? '编辑载具' : '新增载具'" width="480px">
      <el-form ref="formRef" :model="form" :rules="rules" label-width="90px">
        <el-form-item label="设备编码" prop="vehicleCode"><el-input v-model="form.vehicleCode" /></el-form-item>
        <el-form-item label="载具名称"><el-input v-model="form.vehicleName" /></el-form-item>
        <el-form-item label="载具类型" prop="type">
          <el-select v-model="form.type" style="width: 100%">
            <el-option v-for="o in vehicleTypeOptions" :key="o.value" :label="o.label" :value="o.value" />
          </el-select>
        </el-form-item>
        <el-form-item label="标签类型" prop="labelType">
          <el-select v-model="form.labelType" style="width: 100%">
            <el-option v-for="o in labelTypeOptions" :key="o.value" :label="o.label" :value="o.value" />
          </el-select>
        </el-form-item>
        <el-form-item label="基地代码"><el-input v-model="form.baseCode" /></el-form-item>
        <el-form-item label="工厂代码"><el-input v-model="form.factoryCode" /></el-form-item>
        <el-form-item label="描述"><el-input v-model="form.description" type="textarea" /></el-form-item>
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
import { vehicleApi } from '@/api/modules'
import { useCrud } from '@/composables/useCrud'
import { vehicleTypeOptions, labelTypeOptions, labelOf } from '@/utils/enums'

const { loading, list, total, pageNo, pageSize, query, load, search, reset, onPageChange, onSizeChange, handleDelete, handleEnable } =
  useCrud(vehicleApi, { type: null, labelType: null })

const dialogVisible = ref(false)
const formRef = ref()
const form = ref({})
const rules = { vehicleCode: [{ required: true, message: '请输入设备编码', trigger: 'blur' }] }

function openForm(row) {
  form.value = row ? { ...row } : { vehicleCode: '', vehicleName: '', type: 1, labelType: 1, baseCode: '', factoryCode: '', description: '' }
  dialogVisible.value = true
}

async function submitForm() {
  await formRef.value.validate()
  if (form.value.id) await vehicleApi.update(form.value)
  else await vehicleApi.create(form.value)
  ElMessage.success('保存成功')
  dialogVisible.value = false
  load()
}

onMounted(load)
</script>
