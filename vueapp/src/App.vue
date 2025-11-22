<template>
  <div class="app">
    <Navbar v-if="!hideNavbar" />
    <router-view />
  </div>
</template>

<script>
import Navbar from "./components/Navbar.vue";
import { computed, watch } from "vue";
import { useRoute } from "vue-router";

export default {
  components: { Navbar },
  setup() {
    const route = useRoute();

    const hideNavbar = computed(() => route.path === "/Login");

    watch(
      () => route.path,
      (newPath) => {
        console.log("Route changed:", newPath);
      }
    );

    return { hideNavbar };
  },
  mounted() {
    this.$store.dispatch("setUser");
  },
};
</script>

<style scoped>
.app {
  background: linear-gradient(
    352deg,
    rgba(6, 92, 117, 1) 7%,
    rgba(39, 62, 189, 1) 42%,
    rgba(9, 19, 158, 1) 86%
  );
  min-height: 100vh;
}
.app > router-view {
  min-height: auto;
}
</style>
