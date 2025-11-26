using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;

public class ExperimentSpawner : MonoBehaviour
{

    public ExperimentHolder holder;
    public DocumentViewer viewer;

    public VisualTreeAsset experimentTemplate;
    public VisualTreeAsset experimentTierTemplate;

    private VisualElement root;
    private VisualElement scrollView;

    void Start()
    {

        root = GetComponent<UIDocument>().rootVisualElement;
        scrollView = root.Query<ScrollView>("ExperimentHolder");

        setupExperiments();
    }

    void setupExperiments()
    {   

        List<ExperimentTier> tiers = holder.experiments;

        for (int i = 0; i < tiers.Count; i++)
        {

            if (tiers[i].unlocked)
                setupExperimentTier(tiers[i]);
        }
    }
    
    void setupExperimentTier(ExperimentTier tier)
    {
        
        VisualElement newTier = experimentTierTemplate.Instantiate();

        Label title = newTier.Query<Label>("TierName");
        title.text = tier.tierName;

        VisualElement experimentHolder = newTier.Query<VisualElement>("ExperimentHolder");

        List<ExperimentData> data = tier.data;

        for (int i = 0; i < data.Count; i++) {

            setupExperiment(data[i], experimentHolder);
        }

        scrollView.Add(newTier);
    }

    private void setupExperiment(ExperimentData data, VisualElement experimentHolder) {

        VisualElement newExperiment = experimentTemplate.Instantiate();

        Button experimentButton = newExperiment.Query<Button>("ExperimentButton");
        experimentButton.clicked += () => openViewer(data);
        experimentButton.text = data.name;

        experimentHolder.Add(newExperiment);
    }

    private void openViewer(ExperimentData data) {

        viewer.SetupViewer(data);
    }
}
