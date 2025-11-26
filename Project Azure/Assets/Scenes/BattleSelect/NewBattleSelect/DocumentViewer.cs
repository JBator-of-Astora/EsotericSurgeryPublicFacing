using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
using Modifiers;
using UnityEngine.EventSystems;

public class DocumentViewer : MonoBehaviour
{

    // TEMPLATES

    public VisualTreeAsset parameterTemplate;
    public VisualTreeAsset buyableSkillTemplate;
    public VisualTreeAsset grantTierTemplate;
    // END TEMPLATES

    // UI ELEMENTS
    private VisualElement documentRoot;
    private List<Label> enemyLabels;
    private List<VisualElement> enemyIcons;
    private Label experimentTitle;
    private VisualElement parameterField;
    private VisualElement grantField;

    // END ELEMENTS

    // CONTROL VARIABLES
    private List<ExperimentIteration> iterations;
    private int currentDocument;
    public UIDocument document;
    // END CONTROL VARIABLES
    
    void Start()
    {

        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        documentRoot = root.Query<VisualElement>("DocumentViewer");

        documentRoot.style.display = DisplayStyle.None;

        experimentTitle = documentRoot.Query<Label>("ExperimentTitle");
        Button exitButton = documentRoot.Query<Button>("ExitButton");
        exitButton.clicked += exitButtonClicked;

        Button prevButton = documentRoot.Query<Button>("PreviousButton");
        prevButton.clicked += goPreviousDocument;

        Button nextButton = documentRoot.Query<Button>("NextButton");
        nextButton.clicked += goNextDocument;

        grantField = documentRoot.Query<VisualElement>("GrantsField");

        getEnemyUIElements(documentRoot);
    }

    // Pass variable, so documentRoot is forced to be created first
    private void getEnemyUIElements(VisualElement root)
    {

        enemyLabels = new List<Label>();
        enemyIcons = new List<VisualElement>();

        for (int i = 1; i <= 4; i++)
        {

            VisualElement enemy = root.Query<VisualElement>("Subject" + i);

            enemyLabels.Add(enemy.Query<Label>("Name"));
            enemyIcons.Add(enemy.Query<VisualElement>("Icon"));
        }
    }

    public void SetupViewer(ExperimentData data)
    {

        List<ExperimentIteration> iterations = data.iterations;
        this.iterations = iterations;
        currentDocument = 0;

        changeDocument();
        documentRoot.style.display = DisplayStyle.Flex;
    }

    private void goPreviousDocument()
    {

        currentDocument--;

        if (currentDocument < 0)
        {

            currentDocument = iterations.Count - 1;
        }

        changeDocument();
    }

    private void goNextDocument()
    {

        currentDocument++;

        if (currentDocument >= iterations.Count)
            currentDocument = 0;

        changeDocument();
    }

    private void changeDocument()
    {

        ExperimentIteration iteration = iterations[currentDocument];

        setupEnemies(iteration.GetEnemiesForStage(0));
        setupParameters(iteration.GetModifiers());
        setupGrants(iteration.GetRewards());
    }

    private void setupEnemies(List<GameObject> enemies)
    {

        for (int i = 0; i < enemies.Count; i++)
        {

            Damageable enemy = enemies[i].GetComponent<Damageable>();

            enemyLabels[i].text = enemy.name;
            enemyIcons[i].style.backgroundImage = enemy.icon.texture;
        }
    }

    private void setupParameters(List<ModifierName> modifiers)
    {

        for (int i = 0; i < modifiers.Count; i++)
        {

            string parameterName = ModifierSetter.GetModifierAsString(modifiers[i]);
            VisualElement newParameter = parameterTemplate.Instantiate();

            VisualElement descriptionField = newParameter.Query<VisualElement>("Description");

            Button parameterButton = newParameter.Query<Button>("Button");
            parameterButton.text = parameterName;   

            parameterButton.clicked += () => buttonWithDescriptionPaneClicked(descriptionField);

            Label windowName = newParameter.Query<Label>("WindowName");
            windowName.text = parameterName;

            Label parameterDescription = newParameter.Query<Label>("DescriptionText");
            parameterDescription.text = ModifierSetter.GetDescription(modifiers[i]).description;
            
            Button exitButton = newParameter.Query<Button>("ExitButton");
            exitButton.clicked += () => exitButtonClickedDescriptionPane(descriptionField);

            parameterField.Add(newParameter);
        }
    }

    private void setupGrants(List<Reward> rewards)
    {
        
        int grantNum = 0;
        
        VisualElement grantTier = grantTierTemplate.Instantiate();
        grantField.Add(grantTier);

        foreach (Reward reward in rewards) {

            VisualElement newReward = parameterTemplate.Instantiate();

            VisualElement descriptionField = newReward.Query<VisualElement>("Description");

            Button rewardButton = newReward.Query<Button>("Button");
            rewardButton.text = reward.name;
            rewardButton.clicked += () => buttonWithDescriptionPaneClicked(descriptionField);

            Button exitButton = newReward.Query<Button>("ExitButton");
            exitButton.clicked += () => exitButtonClickedDescriptionPane(descriptionField);

            if (grantNum == 2) {

                grantTier = grantTierTemplate.Instantiate();
                grantField.Add(grantTier);

                grantNum = 0;
            }        

            grantTier.Add(newReward);
            grantNum++;
        }
    }

    private void buttonWithDescriptionPaneClicked(VisualElement descriptionPane) {

        descriptionPane.style.display = DisplayStyle.None;
    }

    private void exitButtonClickedDescriptionPane(VisualElement baseParameter) {

        baseParameter.style.display = DisplayStyle.None;
    }
    
    private void parameterHovered()
    {
        

    }
    
    private void exitButtonClicked()
    {

        documentRoot.style.display = DisplayStyle.None;
    }
}