using UnityEngine;
using UnityEngine.UIElements;

public class BattleSelectNew : MonoBehaviour
{

    // UI TEMPLATES
    public VisualTreeAsset experimentTierTemplate;
    public VisualTreeAsset experimentNodeTemplate;

    // UI ELEMENTS
    private VisualElement root;
    private ScrollView experimentScroller;

    // PARAMETERS
    public ExperimentHolder experimentHolder;
    public DocumentViewer documentViewer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        root = GetComponent<UIDocument>().rootVisualElement;
        experimentScroller = root.Query<ScrollView>("ExperimentHolder");

        spawnExperiments();
    }

    private void spawnExperiments() {

        foreach (ExperimentTier tier in experimentHolder.experiments) {

            VisualElement newTier = experimentTierTemplate.Instantiate();

            Label tierName = newTier.Query<Label>("TierName");
            tierName.text = tier.tierName;

            VisualElement tierElementHolder = newTier.Query<VisualElement>("ExperimentHolder");

            experimentScroller.Add(newTier);

            foreach (ExperimentData data in tier.data) {

                VisualElement newNode = experimentNodeTemplate.Instantiate();

                Button experimentButton = newNode.Query<Button>("ExperimentButton");
                
                experimentButton.text = data.name;
                experimentButton.clicked += () => setupDocumentViewer(data);

                tierElementHolder.Add(newNode);
            }
        }
    }

    private void setupDocumentViewer(ExperimentData data) {

        documentViewer.SetupViewer(data);
    }
}
