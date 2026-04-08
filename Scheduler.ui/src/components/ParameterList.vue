<template>
  <dl
    v-if="items.length > 0"
    class="row"
  >
    <div v-for="output in items" :key="output.Name">
      <dt class="col-3">
        {{ output.Name }}:
      </dt>
      <dd class="col-9">
        <div v-if="output.Type == 'collection'">
          <a
            href="#"
            @click="
              showLog(logId, output.Name);
              $event.preventDefault();
            "
          >{{ output.Value }}</a>
        </div>
        <div v-if="output.Type != 'collection'">
          {{ output.Value }}
        </div>
      </dd>
    </div>
  </dl>
</template>
<script>
export default {
  name: "ParameterList",
  emits: ["showLog"],
  props: {
    items: {
      type: Array,
      default: () => [],
    },
    logId: {
      type: Number,
      default: 0,
    },
  },
  methods: {
    showLog(logId, parameterName) {
      this.$emit("showLog", { logId: logId, name: parameterName });
    },
  },
};
</script>