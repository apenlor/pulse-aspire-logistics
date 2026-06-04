import { describe, it, expect } from "vitest";
import { mount } from "@vue/test-utils";
import RiskFilter from "../../app/components/ui/RiskFilter.vue";

describe("RiskFilter.vue", () => {
  it("renders all filter options", () => {
    const wrapper = mount(RiskFilter, {
      props: {
        modelValue: "All", // This is how defineModel is passed in tests
      },
    });
    const buttons = wrapper.findAll("button");
    expect(buttons.length).toBe(5);
    expect(buttons[0].text()).toBe("All Packages");
    expect(buttons[1].text()).toBe("Standard");
  });

  it("emits an update when an option is clicked", async () => {
    const wrapper = mount(RiskFilter, {
      props: {
        modelValue: "All",
        "onUpdate:modelValue": (e: string) =>
          wrapper.setProps({ modelValue: e }),
      },
    });
    // Find the HazardHeat button and click it
    const buttons = wrapper.findAll("button");
    const hazardButton = buttons.find((b) => b.text() === "HazardHeat");

    await hazardButton?.trigger("click");
    // Verify defineModel emitted the updated value
    expect(wrapper.emitted()).toHaveProperty("update:modelValue");
    expect(wrapper.emitted("update:modelValue")?.[0]).toEqual(["HazardHeat"]);
  });
});
