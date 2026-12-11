#include <iostream>
#include <string>
#include <map>
#include <vector>

using namespace std;

class TreeType
{
public:
    string name;
    string color;
    string texture;

    TreeType(string name, string color, string texture)
    {
        this->name = name;
        this->color = color;
        this->texture = texture;
    }
    
    void draw(int x, int y)
    {   
        cout << name << " colored " << color << " drawn at coordinates (" << x << "," << y << ")\n";
    }
};

class Tree
{
public:
    int x;
    int y;
    TreeType *type;

    Tree(int x, int y, TreeType *type)
    {
        this->x = x;
        this->y = y;
        this->type = type;
    }
    
    void draw()
    {
        type->draw(x, y);
    }
};

class TreeTypeFactory
{
private:
    static map<string, TreeType *> types;

public:
    static TreeType *GetTreeType(string name, string color, string texture)
    {
        string key = name + "|" + color + "|" + texture;
        if (types.find(key) == types.end())
        {
            types[key] = new TreeType(name, color, texture);
        }
        return types[key];
    }
    
    static int total()
    {
        return types.size();
    }
    
    static void deletePool()
    {
        for (auto p : types)
        {
            delete p.second;
        }
        types.clear();
    }
};

map<string, TreeType *> TreeTypeFactory::types;

class Forest
{
private:
    vector<Tree> trees;

public:
    void plant(int x, int y, string name, string color, string texture)
    {
        TreeType *type = TreeTypeFactory::GetTreeType(name, color, texture);
        trees.push_back(Tree(x, y, type));
    }
    
    void draw()
    {
        for (unsigned i = 0; i < trees.size(); i++)
        {
            trees[i].draw();
        }
    }

    int total()
    {
        return trees.size();
    }
};

int main()
{
    Forest forest;

    for (int i = 0; i < 10000; i++)
    {
        forest.plant(i + 10, i + 20, "Oak", "Green", "oak.png");
    }

    forest.draw();

    cout << "\nTrees drawn: " << forest.total();
    cout << "\nTree types in memory: " << TreeTypeFactory::total() << "\n";

    TreeTypeFactory::deletePool();

    return 0;
}