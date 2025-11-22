<template>
  <div class="section">
    <div class="block">
      <div class="columns is-mobile is-centered">
        <div class="column is-half">
          <div class="card">

            <div class="field">
              <div
                v-if="errorMessage"
                class="notification is-danger mt-3"
              >
                {{ errorMessage }}
              </div>
              <div class="title"><strong>{{ texts.loginTitle }}</strong></div>
              <p class="control has-icons-left has-icons-right">
                <input
                  v-model="user.email"
                  class="input"
                  type="email"
                  :placeholder="texts.email"
                />
                <span class="icon is-small is-left"><i class="fas fa-envelope"></i></span>
              </p>
            </div>

            <div class="field">
              <p class="control has-icons-left">
                <input
                  v-model="user.password"
                  class="input"
                  type="password"
                  :placeholder="texts.password"
                />
                <span class="icon is-small is-left"><i class="fas fa-lock"></i></span>
              </p>
            </div>

            <div class="field">
              <p class="control">
                <button
                  class="button is-success"
                  @click="login"
                >
                  <strong>{{ texts.login }}</strong>
                </button>
              </p>
              <div class="noSignUp">
                {{ texts.noAccount }}
                <router-link
                  class="button is-info is-inverted is-small"
                  to="/SignUp"
                >
                  {{ texts.signup }}
                </router-link>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { mapState, mapActions } from "vuex";
import { textsData } from "@/resources/translations.js";
import axios from "axios";

export default {
  data() {
    return {
      user: { email: "", password: "" },
      errorMessage: "",
    };
  },
  computed: {
    ...mapState(["language"]),
    texts() {
      return textsData[this.language?.toLowerCase()] || {};
    },
  },
  methods: {
    ...mapActions(["changeLang"]),
    async login() {
      this.errorMessage = "";
      try {
        const response = await axios.post(
          "https://localhost:7154/api/Auth/login",
          this.user,
          { headers: { "Content-Type": "application/json" } }
        );

        if (response?.data?.token) {
          localStorage.setItem("token", response.data.token);
          await this.$store.dispatch("setUser");
          return this.$router.push("/MainPage");
        }
      } catch (error) {
        console.error(error);
        const msg = error.response?.data || "";

        if (msg.includes("User not found")) {
          this.errorMessage = this.texts.loginUserNotFound;
        } else if (
          msg.includes("Invalid password") ||
          msg.includes("Wrong password")
        ) {
          this.errorMessage = this.texts.loginWrongPassword;
        } else {
          this.errorMessage = this.texts.loginUnknownError;
        }
      }
    },
  },
};
</script>

<style scoped>
.card {
  padding: 3rem;
}
</style>