import os
import json
import pandas as pd
import glob
from sklearn.ensemble import RandomForestClassifier
from sklearn.preprocessing import LabelEncoder

# === 1. JSON 로딩 함수 ===
def load_session(file):
    with open(file, 'r', encoding='utf-8') as f:
        raw = json.load(f)
    entry = {
        "mouseIdleTime": raw.get("mouseIdleTime", 0),
        "mouseMoveTime": raw.get("mouseMoveTime", 0),
        "clickCount": raw.get("clickCount", 0),
        "clickAccuracy": raw.get("clickAccuracy", 0),
        "totalTime": raw.get("totalTime", 0),
        "state": raw.get("state", "Unknown")  # 예측할 대상
    }
    for pair in raw.get("buttonClickCounts", []):
        entry[f"click_{pair['key']}"] = pair["value"]
    for pair in raw.get("pageTimeSpent", []):
        entry[f"time_{pair['key']}"] = pair["value"]
    return entry

# === 2. 학습 데이터 로딩 ===
def load_training_data(folder, exclude_file):
    all_data = []
    for file in glob.glob(os.path.join(folder, "session*.json")):
        if os.path.basename(file) == exclude_file:
            continue  # 테스트용 데이터 제외
        all_data.append(load_session(file))
    return pd.DataFrame(all_data)

# === 3. 테스트 데이터 로딩 ===s
def load_test_data(filepath):
    return pd.DataFrame([load_session(filepath)])

# === 4. 분류기 학습 및 예측 ===
def train_and_predict(train_df, test_df):
    train_df.fillna(0, inplace=True)
    test_df.fillna(0, inplace=True)

    # 레이블 인코딩
    le = LabelEncoder()
    train_df['label'] = le.fit_transform(train_df['state'])

    # ✅ 테스트 데이터에 학습 데이터의 컬럼을 맞춰줌
    feature_columns = [col for col in train_df.columns if col not in ['state', 'label']]
    X_train = train_df[feature_columns]
    X_test = test_df.reindex(columns=feature_columns, fill_value=0)
    y_train = train_df['label']

    model = RandomForestClassifier(n_estimators=100, random_state=42)
    model.fit(X_train, y_train)

    pred_label = model.predict(X_test)[0]
    pred_proba = model.predict_proba(X_test)[0]
    predicted_state = le.inverse_transform([pred_label])[0]

    print(f"\n📌 예측된 state: {predicted_state}")
    print(f"📊 확률 분포:")
    for cls_idx, prob in enumerate(pred_proba):
        print(f"  - {le.inverse_transform([cls_idx])[0]}: {prob:.2%}")

# === 5. 실행 ===
if __name__ == "__main__":
    data_dir = "./UserData"
    test_filename = "session37.json"
    test_path = os.path.join(data_dir, test_filename)

    train_df = load_training_data(data_dir, test_filename)
    test_df = load_test_data(test_path)

    train_and_predict(train_df, test_df)
