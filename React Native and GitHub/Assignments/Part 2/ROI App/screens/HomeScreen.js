import React from 'react';
import { View, Text, TouchableOpacity, ImageBackground } from 'react-native';
import styles from '../Styles';

export default function HomeScreen({ navigation }) {
  return (
    <View style={styles.mainContainer}>
      <Text style={styles.title}>Welocome to ROI HR</Text>
      <TouchableOpacity
        style={styles.button}
        onPress={() => navigation.navigate('TaskList')}>
        <Text style={styles.buttonText}>Staff Directory</Text>
      </TouchableOpacity>
      
      <TouchableOpacity
        style={styles.button}
        onPress={() => navigation.navigate('TaskList')}>
        <Text style={styles.buttonText}>News and updates</Text>
      </TouchableOpacity>

       <TouchableOpacity
        style={styles.button}
        onPress={() => navigation.navigate('TaskList')}>
        <Text style={styles.buttonText}>HR Documents</Text>
      </TouchableOpacity>
      <TouchableOpacity
        style={styles.button}
        onPress={() => navigation.navigate('TaskList')}>
        <Text style={styles.buttonText}>Staff Training</Text>
      </TouchableOpacity>
      <TouchableOpacity
        style={styles.button}
        onPress={() => navigation.navigate('Settings')}>
        <Text style={styles.buttonText}>GO TO SETTINGS</Text>
      </TouchableOpacity>
    </View>
  );

  
}
